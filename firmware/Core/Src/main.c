/* USER CODE BEGIN Header */
/**
  ******************************************************************************
  * @file           : main.c
  * @brief          : Main program body
  ******************************************************************************
  * @attention
  *
  * Copyright (c) 2026 STMicroelectronics.
  * All rights reserved.
  *
  * This software is licensed under terms that can be found in the LICENSE file
  * in the root directory of this software component.
  * If no LICENSE file comes with this software, it is provided AS-IS.
  *
  ******************************************************************************
  */
/* USER CODE END Header */
/* Includes ------------------------------------------------------------------*/
#include "main.h"
#include "fatfs.h"
#include "usb_device.h"

/* Private includes ----------------------------------------------------------*/
/* USER CODE BEGIN Includes */
#include "usbd_cdc_if.h"
#include "usbd_cdc.h"
#include <stdio.h>
#include "datn_crc_table.h"
/* USER CODE END Includes */

/* Private typedef -----------------------------------------------------------*/
/* USER CODE BEGIN PTD */

/* USER CODE END PTD */

/* Private define ------------------------------------------------------------*/
/* USER CODE BEGIN PD */

/* USER CODE END PD */

/* Private macro -------------------------------------------------------------*/
/* USER CODE BEGIN PM */

/* USER CODE END PM */

/* Private variables ---------------------------------------------------------*/
SPI_HandleTypeDef hspi1;

TIM_HandleTypeDef htim1;

UART_HandleTypeDef huart1;
DMA_HandleTypeDef hdma_usart1_tx;

/* USER CODE BEGIN PV */
extern USBD_HandleTypeDef hUsbDeviceFS;
/* USER CODE END PV */

/* Private function prototypes -----------------------------------------------*/
void SystemClock_Config(void);
static void MX_GPIO_Init(void);
static void MX_DMA_Init(void);
static void MX_TIM1_Init(void);
static void MX_SPI1_Init(void);
static void MX_USART1_UART_Init(void);
/* USER CODE BEGIN PFP */

/* USER CODE END PFP */

/* Private user code ---------------------------------------------------------*/
/* USER CODE BEGIN 0 */

/* ===== AD7606: THU 256 MAU VAO RAM ===== */
#define BUFFER_SAMPLES 256U
#define ADC_CHANNELS   8U

// Hai byte nhan dien dau goi
#define USB_RAW_HEADER_1   0xA5U
#define USB_RAW_HEADER_2   0x5AU

// Ma loai goi: du lieu ADC RAW
#define USB_RAW_TYPE       0x02U

// Kich thuoc Header
#define USB_RAW_HEADER_SIZE 10U

// Kich thuoc du lieu ADC
#define USB_RAW_DATA_SIZE \
    (BUFFER_SAMPLES * ADC_CHANNELS * 2U)

// Kich thuoc CRC16
#define USB_RAW_CRC_SIZE 2U

// Tong kich thuoc goi du lieu
#define USB_RAW_PACKET_SIZE \
    (USB_RAW_HEADER_SIZE + USB_RAW_DATA_SIZE + USB_RAW_CRC_SIZE)

#define USB_TX_CHUNK_SIZE 1020U

// DIAG v4: A5 5A | 03 | version=04 | 22 truong uint32 | CRC16.
// 4 + (22 * 4) + 2 = 94 byte. Khung RAW 4108 byte KHONG DOI.
#define USB_DIAG_TYPE        0x03U
#define USB_DIAG_VERSION     0x05U
// DIAG v5: 92 byte fields cu + 5*4 Last + 5*4 HoldPeak + CRC16 = 134 byte.
#define USB_DIAG_PACKET_SIZE 134U
// Hien tai 4108B RAW duoc chia thanh 5 chunk (1020,1020,1020,1020,28).
#define USB_RAW_CHUNK_COUNT ((USB_RAW_PACKET_SIZE + USB_TX_CHUNK_SIZE - 1U) / USB_TX_CHUNK_SIZE)
#define USB_DIAG_PERIOD_MS   1000U

// So thu tu khoi du lieu
volatile uint32_t raw_packet_seq = 0;

int16_t bufferA[BUFFER_SAMPLES][ADC_CHANNELS];
int16_t bufferB[BUFFER_SAMPLES][ADC_CHANNELS];

volatile uint16_t buffer_index = 0;
volatile uint8_t active_buffer = 0;
volatile uint8_t bufferA_ready = 0;
volatile uint8_t bufferB_ready = 0;
volatile uint32_t sample_count = 0;
volatile uint32_t buffer_overrun_count = 0;
volatile uint8_t adc_test_done = 0;
volatile float adc_voltage[8] = {0};

volatile int16_t adc_min[8];
volatile int16_t adc_max[8];
volatile float adc_pp_mV[8];

volatile uint32_t processedA = 0;
volatile uint32_t processedB = 0;

volatile uint32_t total_processed_samples = 0;
volatile int32_t sample_difference = 0;

static uint8_t usb_test_msg[] = "STM32 USB CDC OK\r\n";
volatile uint8_t usb_tx_status = 255;

static uint8_t usb_voltage_msg[256];

volatile int16_t adc_avg_raw[8] = {0};
static uint8_t usb_packet[20];
static uint8_t packet_seq = 0;

// Count of TIM1 CC2 read opportunities (one per CONVST period).
// The DIAG field at offset 12 remains a count of acquisition interrupts.
volatile uint32_t adc_busy_irq_count = 0;

// TIM1: 72 MHz, PSC=0, ARR=2399 -> 30 kHz, 2400 timer ticks/period.
// CH1 (PA8) produces CONVST. CH2 has NO GPIO output; CC2IF triggers
// a CPU interrupt exactly 10 us (720 ticks) after start of each period.
// AD7606 requires OS[2:0]=000 (oversampling OFF): conversion <= 4.15 us.
// Do not use 10 us with higher oversampling without recalculating timings.
#define ADC_READ_CC2_TICKS          720U
#define ADC_ISR_LATE_LIMIT_TICKS    1440U
#define ADC_ISR_MIN_INTERVAL_CYCLES 1200U
#define ADC_ISR_MAX_INTERVAL_CYCLES 3600U

// If data is not ready, or a timer callback is too early/late,
// stop acquisition (fail closed). Never silently squeeze a missing
// timestamp out of the BIN file.
volatile uint32_t adc_not_ready_count = 0U;
volatile uint32_t adc_timer_late_count = 0U;
volatile uint32_t adc_timer_interval_fault_count = 0U;
static volatile uint32_t adc_last_cc2_cycles = 0U;
static volatile uint8_t adc_last_cc2_valid = 0U;

// So bo mau bi bo qua do buffer ban
volatile uint32_t dropped_sample_count = 0;

// Danh dau trang thai buffer dang bi chan
volatile uint8_t buffer_blocked = 0;

/* Bao ve RAW/BIN tren dung kien truc 2 buffer A/B.
 * Sau loi thu: loai block dang thu do, khong ghep mau truoc/sau loi.
 * SEQ bo qua 1 gia tri tai block hop le ke tiep de PC nhan ra diem dut.
 * SEQ gap la CO DANH DAU, khong phai so mau mat thuc te!
 * dropped_sample_count ghi so nhom 8 mau bi bo, gom ca mau block do.
 */
static volatile uint8_t raw_seq_gap_pending = 0U;
static void DATN_AccountGap(uint32_t lost_sets)
{
    if (buffer_index != 0U)
    {
        /* These samples were temporarily written to RAM but never
         * published as a complete RAW frame. Do not count them as saved. */
        uint32_t discarded = (uint32_t)buffer_index;
        sample_count -= discarded;  /* uint32 wraparound is intentional. */
        dropped_sample_count += discarded;
        buffer_index = 0U;
    }
    dropped_sample_count += lost_sets;
    raw_seq_gap_pending = 1U;
}


// Bo dem truyen USB nho, dung lai cho moi lan truyen
static uint8_t usb_raw_chunk[USB_TX_CHUNK_SIZE];

// Con tro den buffer dang duoc truyen
static const int16_t (*raw_source)[ADC_CHANNELS] = 0;

// 0 = Buffer A, 1 = Buffer B
static uint8_t raw_source_id = 0;

// Vi tri byte tiep theo trong goi 4108 byte
static uint16_t raw_offset = 0;

// CRC cua cac byte da dong goi
static uint16_t raw_crc = 0xFFFFU;

// USB dang truyen mot doan hay khong
static uint8_t raw_inflight = 0;

// So thu tu cua goi dang truyen
static uint32_t raw_current_seq = 0;

// So thu tu duoc gan khi moi buffer day
volatile uint32_t bufferA_sequence = 0;
volatile uint32_t bufferB_sequence = 0;

// Cac bien thong ke
volatile uint32_t raw_frames_sent = 0;
volatile uint32_t usb_busy_count = 0;
volatile uint32_t usb_fail_count = 0;

// Bo dem chan doan duoc dong goi RIENG, khong chen vao giua RAW.
static uint8_t usb_diag_packet[USB_DIAG_PACKET_SIZE];
static uint8_t diag_inflight = 0U;
static uint32_t diag_last_tick = 0U;
volatile uint32_t diag_frames_sent = 0U;

// do thoi gian giu buffer va cho USB bang DWT CYCCNT.
// buffer_*_ready_cycles duoc gan tai ngat BUSY khi buffer vua du 256 mau.
// Thoi gian giu = luc danh dau READY -> luc USB hoan thanh toan bo frame.
volatile uint32_t bufferA_ready_cycles = 0U;
volatile uint32_t bufferB_ready_cycles = 0U;
volatile uint32_t buffer_hold_last_us = 0U;
volatile uint32_t buffer_hold_max_us = 0U;
volatile uint32_t buffer_hold_over_limit = 0U;
volatile uint32_t usb_wait_polls = 0U;

// Thoi gian CPU tao tung chunk RAW va thoi gian TxState ban.
// Thoi gian tinh tu khi chunk duoc USB chap nhan den khi main quan sat
// TxState ve 0; BAO GOM do tre kiem tra trang thai trong main loop.
// Do khong chen them code vao EXTI, nen khong tang tai trong ngat AD7606.
static uint32_t raw_prep_cycles = 0U;
static uint32_t raw_tx_pending_cycles = 0U;
static uint32_t raw_tx_accepted_cycle = 0U;
static uint8_t raw_tx_timing_active = 0U;
volatile uint32_t raw_prep_last_us = 0U;
volatile uint32_t raw_tx_pending_last_us = 0U;
volatile uint32_t raw_prep_max_us = 0U;
volatile uint32_t raw_tx_pending_max_us = 0U;
volatile uint32_t hold_peak_prep_us = 0U;
volatile uint32_t hold_peak_tx_pending_us = 0U;

// do TxState cho RIENG 5 chunk cua tung frame RAW.
// Luu thoi gian cua khung cuoi VA cua CHINH khung co Hold Max.
// Chi do trong main loop; khong chen xu ly vao ngat AD7606.
static uint32_t chunk_wait_current_us[USB_RAW_CHUNK_COUNT];
static uint32_t chunk_wait_last_us[USB_RAW_CHUNK_COUNT];
static uint32_t chunk_wait_peak_hold_us[USB_RAW_CHUNK_COUNT];
static uint8_t chunk_inflight_index = 0U;
static uint8_t led_error_latched = 0U;

// Khoi tao sau SystemClock_Config(). Gia tri 72 o 72 MHz, nhung duoc
// cap nhat tu SystemCoreClock de tranh phu thuoc hang so.
static uint32_t cpu_cycles_per_us = 72U;
static uint32_t buffer_hold_limit_us = 8533U;

static void DATN_Timing_Init(void)
{
    SystemCoreClockUpdate();
    cpu_cycles_per_us = SystemCoreClock / 1000000U;
    if (cpu_cycles_per_us == 0U) cpu_cycles_per_us = 1U;

    // TIM1 clock tren mach hien tai = PCLK2 = HCLK (APB2 prescaler 1).
    uint32_t timer_hz = HAL_RCC_GetPCLK2Freq() /
        ((uint32_t)htim1.Init.Prescaler + 1U) /
        ((uint32_t)htim1.Init.Period + 1U);
    if (timer_hz != 0U)
        buffer_hold_limit_us = (BUFFER_SAMPLES * 1000000U) / timer_hz;

    CoreDebug->DEMCR |= CoreDebug_DEMCR_TRCENA_Msk;
    DWT->CYCCNT = 0U;
    DWT->CTRL |= DWT_CTRL_CYCCNTENA_Msk;
}

// Goi khi da xac nhan truyen xong frame RAW va ngay truoc khi xoa READY.
// De giam tai ISR, phep chia sang micro giay CHI thuc hien o main loop.
static void DATN_Timing_OnRawFinished(uint8_t source_id)
{
    uint32_t start = (source_id == 0U)
        ? bufferA_ready_cycles : bufferB_ready_cycles;
    uint32_t elapsed_cycles = (uint32_t)(DWT->CYCCNT - start);
    uint32_t elapsed_us = elapsed_cycles / cpu_cycles_per_us;
    uint32_t prep_us = raw_prep_cycles / cpu_cycles_per_us;
    uint32_t tx_us = raw_tx_pending_cycles / cpu_cycles_per_us;
    buffer_hold_last_us = elapsed_us;
    raw_prep_last_us = prep_us;
    raw_tx_pending_last_us = tx_us;
    // Snapshot 5 chunk moi nhat, ngay khi frame hoan tat.
    for (uint8_t k = 0U; k < USB_RAW_CHUNK_COUNT; ++k)
        chunk_wait_last_us[k] = chunk_wait_current_us[k];
    if (prep_us > raw_prep_max_us) raw_prep_max_us = prep_us;
    if (tx_us > raw_tx_pending_max_us) raw_tx_pending_max_us = tx_us;
    // CPU/USB o day la CUNG khung sinh ra Hold Max, khong phai max rieng.
    if (elapsed_us > buffer_hold_max_us)
    {
        buffer_hold_max_us = elapsed_us;
        hold_peak_prep_us = prep_us;
        hold_peak_tx_pending_us = tx_us;
        for (uint8_t k = 0U; k < USB_RAW_CHUNK_COUNT; ++k)
            chunk_wait_peak_hold_us[k] = chunk_wait_current_us[k];
    }
    if (elapsed_us >= buffer_hold_limit_us)
        buffer_hold_over_limit++;
}

// ===== DIEU KHIEN THU MAU QUA USB CDC (PC -> STM32) =====
// 0 IDLE, 1 RUNNING, 2 STOP_PENDING, 3 DRAINING.
// STOP_PENDING: cho du 256 mau, khong cat khung RAW.
// DRAINING: ngung TIM1, gui xong cac buffer da day roi ve IDLE.
#define SAMPLE_IDLE          0U
#define SAMPLE_RUNNING       1U
#define SAMPLE_STOP_PENDING  2U
#define SAMPLE_DRAINING      3U

volatile uint32_t sampling_state = SAMPLE_IDLE;
static volatile uint8_t usb_start_requested = 0U;
static volatile uint8_t usb_stop_requested = 0U;
static uint8_t sampling_pwm_started = 0U;
/* Set from CDC_DeInit_FS, including fast reset/re-enumeration between polls. */
static volatile uint8_t datn_usb_disconnected = 0U;
void DATN_USB_OnDisconnect(void)
{
    datn_usb_disconnected = 1U;
}


// Chuoi ASCII START\n / STOP\n; co the tach qua nhieu USB packet.
static char usb_cmd_text[8];
static uint8_t usb_cmd_len = 0U;


// Goi tu CDC_Receive_FS() trong usbd_cdc_if.c (USB RX interrupt).
// Chi doc lenh/gan flag; KHONG goi HAL_TIM_PWM_Start/Stop o day.
void DATN_USB_OnReceive(const uint8_t *data, uint32_t len)
{
    for (uint32_t i = 0U; i < len; ++i)
    {
        uint8_t c = data[i];
        if (c == '\r') continue;
        if (c == '\n')
        {
            if (usb_cmd_len == 5U &&
                usb_cmd_text[0] == 'S' && usb_cmd_text[1] == 'T' &&
                usb_cmd_text[2] == 'A' && usb_cmd_text[3] == 'R' &&
                usb_cmd_text[4] == 'T')
                usb_start_requested = 1U;
            else if (usb_cmd_len == 4U &&
                     usb_cmd_text[0] == 'S' && usb_cmd_text[1] == 'T' &&
                     usb_cmd_text[2] == 'O' && usb_cmd_text[3] == 'P')
                usb_stop_requested = 1U;
            usb_cmd_len = 0U;
        }
        else if (c >= 'A' && c <= 'Z' &&
                 usb_cmd_len < sizeof(usb_cmd_text))
        {
            usb_cmd_text[usb_cmd_len++] = (char)c;
        }
        else
        {
            usb_cmd_len = 0U; // Lenh sai/qua dai: bo qua den lan thu tiep.
        }
    }
}

// Xu ly START/STOP trong while(1), KHONG trong ngat USB.
static void Sampling_ControlTask(void)
{
    /* 0 = ready, 1 = TX busy, 2 = unconfigured. Safe on USB reset. */
    uint8_t usb_tx_state = DATN_USB_GetTxState();
    uint8_t usb_configured =
        (usb_tx_state != 2U && datn_usb_disconnected == 0U);

    // Rut USB: dung ngay, khong the dam bao truyen het du lieu con lai.
    // Khac STOP tu WinForms: STOP tu WinForms se drain du 256 mau/khung.
    if (!usb_configured)
    {
        if (sampling_pwm_started)
        {
            HAL_TIM_PWM_Stop(&htim1, TIM_CHANNEL_1);
            sampling_pwm_started = 0U;
        }
        uint32_t primask = __get_PRIMASK();
        __disable_irq();
        sampling_state = SAMPLE_IDLE;
        bufferA_ready = bufferB_ready = 0U;
        buffer_index = 0U;
        active_buffer = 0U;
        usb_start_requested = 0U;
        usb_stop_requested = 0U;
        /* A reset never counts as completion of an in-flight RAW chunk.
         * Drop stale transport state before a new connection can reuse it. */
        raw_source = 0;
        raw_inflight = 0U;
        diag_inflight = 0U;
        raw_offset = 0U;
        raw_crc = 0xFFFFU;
        datn_usb_disconnected = 0U;
        if ((primask & 1U) == 0U) __enable_irq();
        return;
    }

    // STOP uu tien hon START, khong reset buffer trong luc dang gui.
    if (usb_stop_requested)
    {
        usb_stop_requested = 0U;
        if (sampling_state == SAMPLE_RUNNING)
            sampling_state = SAMPLE_STOP_PENDING;
    }

    if (sampling_state == SAMPLE_DRAINING)
    {
        // Timer da duoc dung dung tai ranh gioi block trong BUSY ISR.
        if (sampling_pwm_started)
        {
            HAL_TIM_PWM_Stop(&htim1, TIM_CHANNEL_1);
            sampling_pwm_started = 0U;
        }
        // Khong xoa buffer da day: USB_RAW_Task() se truyen not.
        if (!bufferA_ready && !bufferB_ready &&
            raw_source == 0 && !raw_inflight)
        {
            sampling_state = SAMPLE_IDLE;
            // Gui goi DIAG trang thai IDLE som cho WinForms.
            diag_last_tick = HAL_GetTick() - USB_DIAG_PERIOD_MS;
        }
    }

    // Chi START khi da STOP va USB transmit hoan toan ranh.
    if (usb_start_requested && sampling_state == SAMPLE_IDLE)
    {
        if (raw_source != 0 || raw_inflight || diag_inflight ||
            datn_usb_disconnected || DATN_USB_GetTxState() != 0U)
            return;
        usb_start_requested = 0U;

        // Moi phien thu: reset buffer, sequence, thong ke.
        // Chua START timer, khoa ngat ngan de snapshot/reset nguyen tu.
        uint32_t primask = __get_PRIMASK();
        __disable_irq();
        buffer_index = 0U;
        active_buffer = 0U;
        bufferA_ready = bufferB_ready = 0U;
        buffer_blocked = 0U;
        raw_seq_gap_pending = 0U;
        bufferA_sequence = bufferB_sequence = 0U;
        raw_packet_seq = 0U;
        adc_busy_irq_count = sample_count = 0U;
        adc_not_ready_count = 0U;
        adc_timer_late_count = 0U;
        adc_timer_interval_fault_count = 0U;
        adc_last_cc2_cycles = 0U;
        adc_last_cc2_valid = 0U;
        dropped_sample_count = buffer_overrun_count = 0U;
				led_error_latched = 0U;
        processedA = processedB = 0U;
        raw_frames_sent = usb_busy_count = usb_fail_count = 0U;
        total_processed_samples = 0U;
        sample_difference = 0;
        raw_offset = 0U;
        raw_crc = 0xFFFFU;
        bufferA_ready_cycles = bufferB_ready_cycles = 0U;
        buffer_hold_last_us = buffer_hold_max_us = 0U;
        buffer_hold_over_limit = usb_wait_polls = 0U;
        raw_prep_cycles = raw_tx_pending_cycles = 0U;
        raw_tx_accepted_cycle = 0U;
        raw_tx_timing_active = 0U;
        raw_prep_last_us = raw_tx_pending_last_us = 0U;
        raw_prep_max_us = raw_tx_pending_max_us = 0U;
        hold_peak_prep_us = hold_peak_tx_pending_us = 0U;
        chunk_inflight_index = 0U;
        for (uint8_t k = 0U; k < USB_RAW_CHUNK_COUNT; ++k)
        {
            chunk_wait_current_us[k] = 0U;
            chunk_wait_last_us[k] = 0U;
            chunk_wait_peak_hold_us[k] = 0U;
        }
        sampling_state = SAMPLE_RUNNING;
        if ((primask & 1U) == 0U) __enable_irq();

        __HAL_TIM_SET_COUNTER(&htim1, 0U);
        // Clear any stale CC2 compare flag before new acquisition run.
        TIM1->SR = (uint16_t)(~TIM_SR_CC2IF);
        if (HAL_TIM_PWM_Start(&htim1, TIM_CHANNEL_1) == HAL_OK)
            sampling_pwm_started = 1U;
        else
            sampling_state = SAMPLE_IDLE;
    }
}


//tinh dien ap trung binh cua 256 mau
void ADC_ProcessBuffer(
    const int16_t buffer[BUFFER_SAMPLES][ADC_CHANNELS])
{
    for (uint8_t ch = 0; ch < ADC_CHANNELS; ch++)
    {
        int32_t sum = 0;

        for (uint16_t i = 0; i < BUFFER_SAMPLES; i++)
        {
            sum += buffer[i][ch];
        }

        float avg = (float)sum / BUFFER_SAMPLES;
				adc_avg_raw[ch] = (int16_t)(sum / BUFFER_SAMPLES);
        // Chuyen ADC sang dien ap, dai +/-10V
        adc_voltage[ch] = avg * 10.0f / 32768.0f;
    }
}

void AD7606_reset(void)
{
    HAL_GPIO_WritePin(GPIOA, GPIO_PIN_9, GPIO_PIN_SET);
    HAL_Delay(1);
    HAL_GPIO_WritePin(GPIOA, GPIO_PIN_9, GPIO_PIN_RESET);
    HAL_Delay(1);
}

static inline uint16_t AD7606_ReadBus(void)
{
    return (uint16_t)((GPIOA->IDR & 0x00FFU) |
                      (GPIOB->IDR & 0xFF00U));
}

static void AD7606_ReadAll(int16_t *destination)
{
    /* CS cua AD7606 = PA10, RD = PB1. */
    GPIOA->BRR = GPIO_PIN_10;

    for (uint8_t ch = 0; ch < ADC_CHANNELS; ch++)
    {
        GPIOB->BRR = GPIO_PIN_1;
        __NOP(); __NOP(); __NOP(); __NOP();

        destination[ch] = (int16_t)AD7606_ReadBus();

        GPIOB->BSRR = GPIO_PIN_1;
        __NOP(); __NOP(); __NOP(); __NOP();
    }

    GPIOA->BSRR = GPIO_PIN_10;
}


// Called only from TIM1_CC_IRQHandler at a fixed offset from CONVST.
// A timer event cannot be generated more than once per timer period.
static void DATN_RecordOneADCSet(void)
{
    // Kiem tra buffer sap duoc ghi co dang ban khong
    if ((active_buffer == 0U && bufferA_ready != 0U) ||
        (active_buffer == 1U && bufferB_ready != 0U))
    {
        // Khong ghi de du lieu chua duoc xu ly.
        // DATN_AccountGap() se dem chinh xac 1 co hoi hien tai.

        // Dem mot lan khi bat dau trang thai bi chan
        if (buffer_blocked == 0U)
        {
            buffer_overrun_count++;
            buffer_blocked = 1U;
        }
        /* Buffer bi ban: khong overwrite byte USB dang gui.
         * Tiep tuc timer, dem moi co hoi mau bi loai; thu lai khi
         * USB da hoan tat va clear *_ready. */
        DATN_AccountGap(1U);
        if (sampling_state == SAMPLE_STOP_PENDING)
        {
            /* Nguoi dung da yeu cau STOP, khong doi block moi vo han. */
            TIM1->CR1 &= ~TIM_CR1_CEN;
            sampling_state = SAMPLE_DRAINING;
        }
        return;
    }

    // Buffer da san sang nhan du lieu
    buffer_blocked = 0U;

    // Doc 8 kenh ADC vao buffer dang hoat dong
    if (active_buffer == 0U)
    {
        AD7606_ReadAll(bufferA[buffer_index]);
    }
    else
    {
        AD7606_ReadAll(bufferB[buffer_index]);
    }

    // Tang so bo mau da luu thanh cong
    sample_count++;
    buffer_index++;

    // Kiem tra da thu du 256 mau chua
    if (buffer_index >= BUFFER_SAMPLES)
		{
				buffer_index = 0U;

				if (active_buffer == 0U)
				{
						// Gan so thu tu cho Buffer A
                        if (raw_seq_gap_pending)
                        {
                            ++raw_packet_seq; /* 1 SEQ bo qua de canh bao doan dut */
                            raw_seq_gap_pending = 0U;
                        }
						bufferA_sequence = raw_packet_seq++;
						bufferA_ready_cycles = DWT->CYCCNT;

						__DMB();
						bufferA_ready = 1U;
						active_buffer = 1U;
				}
				else
				{
						// Gan so thu tu cho Buffer B
                        if (raw_seq_gap_pending)
                        {
                            ++raw_packet_seq;
                            raw_seq_gap_pending = 0U;
                        }
						bufferB_sequence = raw_packet_seq++;
						bufferB_ready_cycles = DWT->CYCCNT;

						__DMB();
						bufferB_ready = 1U;
						active_buffer = 0U;
				}

        // STOP hoan tat DUNG tai ranh gioi 256 mau.
        // Da doc xong mau cuoi cua frame tai moc TIM1 CC2.
        if (sampling_state == SAMPLE_STOP_PENDING)
        {
            TIM1->CR1 &= ~TIM_CR1_CEN; // dung counter ngay trong ISR
            sampling_state = SAMPLE_DRAINING;
        }
		}
 }

// One reading per TIM1 period: hardware-scheduled, no BUSY EXTI dependency.
// The original stm32f1xx_it.c has no TIM1_CC_IRQHandler; this strong
// symbol in main.c overrides the weak vector in startup_stm32f103*.s.
void TIM1_CC_IRQHandler(void)
{
    if ((TIM1->SR & TIM_SR_CC2IF) == 0U)
        return;
    // STM32 TIM status flags are cleared by writing 0 to that flag.
    TIM1->SR = (uint16_t)(~TIM_SR_CC2IF);

    if (sampling_state != SAMPLE_RUNNING &&
        sampling_state != SAMPLE_STOP_PENDING)
        return;

    adc_busy_irq_count++; // TIM1 CC2 count, NOT BUSY edge count

    // If interrupt service is delayed far into the next conversion,
    // refuse to read misaligned/stale data; record an explicit failure.
    const uint32_t cnt = TIM1->CNT;
    const uint32_t now = DWT->CYCCNT;
    const uint32_t delta = (uint32_t)(now - adc_last_cc2_cycles);
    const uint8_t have_previous = adc_last_cc2_valid;
    adc_last_cc2_cycles = now;
    adc_last_cc2_valid = 1U;
    if (cnt < ADC_READ_CC2_TICKS || cnt > ADC_ISR_LATE_LIMIT_TICKS)
    {
        adc_timer_late_count++;
        goto sampling_fault;
    }

    if (have_previous != 0U)
    {
        if (delta < ADC_ISR_MIN_INTERVAL_CYCLES ||
            delta > ADC_ISR_MAX_INTERVAL_CYCLES)
        {
            adc_timer_interval_fault_count++;
            goto sampling_fault;
        }
    }

    // 10 us after CONVST, AD7606 BUSY must be LOW with OS=000.
    // Don't let a glitch on BUSY trigger a new reading: just CHECK the pin.
    if ((GPIOA->IDR & GPIO_PIN_15) != 0U)
    {
        adc_not_ready_count++;
        goto sampling_fault;
    }

    DATN_RecordOneADCSet();
    return;

sampling_fault:
    /* Loi 1 chu ky: khong doc ADC cu / ghi du block do.
     * Bo block dang thu do, bao mat mau, nhung TIM1 tiep tuc chay.
     * Neu ISR bo lo nhieu chu ky, so chu ky bo qua CHUA duoc dem het;
     * SEQ gap chi bao dut quang, khong phai trục thoi gian tuyet doi. */
    DATN_AccountGap(1U);
    if (sampling_state == SAMPLE_STOP_PENDING)
    {
        TIM1->CR1 &= ~TIM_CR1_CEN;
        sampling_state = SAMPLE_DRAINING;
    }
}

// CRC16/CCITT-FALSE:
// Polynomial = 0x1021, Init = 0xFFFF
// Lookup 256 entries: CRC16-CCITT-FALSE; phai init truoc lay mau.
/* CRC16 table stored in FLASH, saves 512 bytes of SRAM.
 * Matches original polynomial 0x1021 and init 0xFFFF. */
static uint16_t RAW_CRC16_Update(uint16_t crc, uint8_t data)
{
    uint8_t index = (uint8_t)((crc >> 8) ^ data);
    return (uint16_t)((crc << 8) ^ datn_crc_table[index]);
}


// Tao chunk RAW nhanh, khong tinh lai sample/channel
// cho tung byte. STM32F103 (Cortex-M3) little-endian, int16_t = 2 byte.
// buffer[256][8] trong RAM la lien tiep theo thu tu sample -> channel.
// Ket qua khung va CRC16 GIU NGUYEN y het phien ban RAW_GetByte().
//
// CRC chi cap nhat cho HEADER va ADC DATA, khong bao gom 2 byte CRC cuoi.
// next_crc duoc tinh tam; caller chi commit neu CDC_Transmit_FS()==USBD_OK.
static void RAW_BuildChunkFast(uint16_t start_pos,
                               uint16_t length,
                               uint16_t *next_crc)
{
    uint16_t pos = start_pos;
    uint16_t written = 0U;
    uint16_t crc = *next_crc;
    const uint16_t payload_end =
        (uint16_t)(USB_RAW_HEADER_SIZE + USB_RAW_DATA_SIZE);

    // 1. Header 10 byte: A5 5A, type, SEQ LE, 256 LE, 8 channels.
    // Header chi nam trong chunk dau tien voi kich thuoc 1020 byte.
    if (pos < USB_RAW_HEADER_SIZE)
    {
        const uint8_t header[USB_RAW_HEADER_SIZE] = {
            USB_RAW_HEADER_1,
            USB_RAW_HEADER_2,
            USB_RAW_TYPE,
            (uint8_t)(raw_current_seq),
            (uint8_t)(raw_current_seq >> 8),
            (uint8_t)(raw_current_seq >> 16),
            (uint8_t)(raw_current_seq >> 24),
            (uint8_t)(BUFFER_SAMPLES),
            (uint8_t)(BUFFER_SAMPLES >> 8),
            ADC_CHANNELS
        };
        uint16_t count = (uint16_t)(USB_RAW_HEADER_SIZE - pos);
        if (count > length) count = length;
        for (uint16_t i = 0U; i < count; ++i)
        {
            uint8_t b = header[pos + i];
            usb_raw_chunk[written + i] = b;
            crc = RAW_CRC16_Update(crc, b);
        }
        pos = (uint16_t)(pos + count);
        written = (uint16_t)(written + count);
    }

    // ADC: truy cap truc tiep 4096 byte lien tiep trong RAM.
    // Vung nho int16_t tren STM32 little-endian dung chinh xac format BIN.
    if (written < length && pos < payload_end)
    {
        const uint8_t *adc_bytes = (const uint8_t *)&raw_source[0][0];
        uint16_t adc_pos = (uint16_t)(pos - USB_RAW_HEADER_SIZE);
        uint16_t count = (uint16_t)(payload_end - pos);
        uint16_t room = (uint16_t)(length - written);
        if (count > room) count = room;
        for (uint16_t i = 0U; i < count; ++i)
        {
            uint8_t b = adc_bytes[adc_pos + i];
            usb_raw_chunk[written + i] = b;
            crc = RAW_CRC16_Update(crc, b);
        }
        pos = (uint16_t)(pos + count);
        written = (uint16_t)(written + count);
    }

    // 3. 2 byte CRC16-CCITT-FALSE little-endian.
    // Khong tinh CRC tren chinh 2 byte CRC.
    while (written < length)
    {
        usb_raw_chunk[written] = (pos == payload_end)
            ? (uint8_t)crc : (uint8_t)(crc >> 8);
        ++written;
        ++pos;
    }
    *next_crc = crc;
}


// Ghi mot so uint32 theo thu tu little-endian (giong RAW sequence).
static void DIAG_PutU32(uint8_t *p, uint16_t pos, uint32_t v)
{
    p[pos]     = (uint8_t)(v);
    p[pos + 1] = (uint8_t)(v >> 8);
    p[pos + 2] = (uint8_t)(v >> 16);
    p[pos + 3] = (uint8_t)(v >> 24);
}

// Tao goi chan doan v2 54 byte. Khong dung printf/float de giam tai CPU.
// Layout:
// [0..1]   A5 5A; [2] type 03; [3] version 02
// [4..7]   tick_ms
// [8..11]  sample_rate_hz (TIM1)
// [12..15] adc_busy_irq_count
// [16..19] sample_count
// [20..23] dropped_sample_count
// [24..27] buffer_overrun_count
// [28..31] processedA
// [32..35] processedB
// [36..39] usb_busy_count
// [40..43] usb_fail_count
// [44..47] raw_frames_sent
// [48..51] sampling_state (0 IDLE, 1 RUN, 2 STOP_PENDING, 3 DRAINING)
// DIAG v3 bo sung:
// [52..55] buffer_hold_last_us (READY -> truyen xong RAW)
// [56..59] buffer_hold_max_us (max tu START)
// [60..63] buffer_hold_over_limit (so buffer giu >= 8,533 ms @30kHz)
// [64..67] usb_wait_polls (so vong USB_RAW_Task thay TxState!=0)
// DIAG v4 bo sung sau 16 truong v3:
// [68..71] raw_prep_last_us: tao 4108 byte va CRC cua khung cuoi
// [72..75] raw_tx_pending_last_us: tong TxState cho cua khung cuoi
// [76..79] hold_peak_prep_us: CPU prep tai khung co Hold Max
// [80..83] hold_peak_tx_pending_us: TxState cho tai khung Hold Max
// [84..87] raw_prep_max_us: CPU prep lon nhat cua 1 khung
// [88..91] raw_tx_pending_max_us: TxState cho lon nhat cua 1 khung
// DIAG v5 bo sung:
// [92..111] 5 x uint32 thoi gian cho USB cua KHUNG CUOI (chunk 1..5).
// [112..131] 5 x uint32 thoi gian cho USB tai CHINH KHUNG HOLD MAX.
// [132..133] CRC16-CCITT-FALSE cua byte [0..131].
static void DIAG_BuildPacket(uint32_t tick_ms)
{
    uint32_t busy_irq, saved, dropped, overrun;
    uint32_t proc_a, proc_b, usb_busy, usb_fail, raw_sent, state;

    // Snapshot NHAT QUAN nhung bo dem duoc sua trong ISR.
    // Doan ngat rat ngan, khong phai cho USB khi dang khoa ngat.
    uint32_t primask = __get_PRIMASK();
    __disable_irq();
    busy_irq = adc_busy_irq_count;
    saved = sample_count;
    dropped = dropped_sample_count;
    overrun = buffer_overrun_count;
    proc_a = processedA;
    proc_b = processedB;
    usb_busy = usb_busy_count;
    usb_fail = usb_fail_count;
    raw_sent = raw_frames_sent;
    state = sampling_state;
    if ((primask & 1U) == 0U) __enable_irq();

    // Voi main.c duoc cung cap, APB2 prescaler = 1, TIM1 clock=PCLK2=72 MHz.
    uint32_t rate_hz = HAL_RCC_GetPCLK2Freq() /
        ((uint32_t)htim1.Init.Prescaler + 1U) /
        ((uint32_t)htim1.Init.Period + 1U);

    usb_diag_packet[0] = USB_RAW_HEADER_1;
    usb_diag_packet[1] = USB_RAW_HEADER_2;
    usb_diag_packet[2] = USB_DIAG_TYPE;
    usb_diag_packet[3] = USB_DIAG_VERSION;
    DIAG_PutU32(usb_diag_packet, 4U, tick_ms);
    DIAG_PutU32(usb_diag_packet, 8U, rate_hz);
    DIAG_PutU32(usb_diag_packet, 12U, busy_irq);
    DIAG_PutU32(usb_diag_packet, 16U, saved);
    DIAG_PutU32(usb_diag_packet, 20U, dropped);
    DIAG_PutU32(usb_diag_packet, 24U, overrun);
    DIAG_PutU32(usb_diag_packet, 28U, proc_a);
    DIAG_PutU32(usb_diag_packet, 32U, proc_b);
    DIAG_PutU32(usb_diag_packet, 36U, usb_busy);
    DIAG_PutU32(usb_diag_packet, 40U, usb_fail);
    DIAG_PutU32(usb_diag_packet, 44U, raw_sent);
    DIAG_PutU32(usb_diag_packet, 48U, state);
    DIAG_PutU32(usb_diag_packet, 52U, buffer_hold_last_us);
    DIAG_PutU32(usb_diag_packet, 56U, buffer_hold_max_us);
    DIAG_PutU32(usb_diag_packet, 60U, buffer_hold_over_limit);
    DIAG_PutU32(usb_diag_packet, 64U, usb_wait_polls);
    DIAG_PutU32(usb_diag_packet, 68U, raw_prep_last_us);
    DIAG_PutU32(usb_diag_packet, 72U, raw_tx_pending_last_us);
    DIAG_PutU32(usb_diag_packet, 76U, hold_peak_prep_us);
    DIAG_PutU32(usb_diag_packet, 80U, hold_peak_tx_pending_us);
    DIAG_PutU32(usb_diag_packet, 84U, raw_prep_max_us);
    DIAG_PutU32(usb_diag_packet, 88U, raw_tx_pending_max_us);
    for (uint8_t k = 0U; k < USB_RAW_CHUNK_COUNT; ++k)
    {
        DIAG_PutU32(usb_diag_packet, (uint16_t)(92U + 4U*k), chunk_wait_last_us[k]);
        DIAG_PutU32(usb_diag_packet, (uint16_t)(112U + 4U*k), chunk_wait_peak_hold_us[k]);
    }

    uint16_t crc = 0xFFFFU;
    for (uint16_t i = 0U; i < USB_DIAG_PACKET_SIZE - 2U; i++)
        crc = RAW_CRC16_Update(crc, usb_diag_packet[i]);
    usb_diag_packet[USB_DIAG_PACKET_SIZE - 2U] = (uint8_t)crc;
    usb_diag_packet[USB_DIAG_PACKET_SIZE - 1U] = (uint8_t)(crc >> 8);
}

void USB_RAW_Task(void)
{
    // USB may reset between any two main-loop polls; recovery is in
    // Sampling_ControlTask(), not a fictitious completion of old data.
    if (datn_usb_disconnected || DATN_USB_GetTxState() == 2U)
        return;

    // Neu packet DIAG van dang duoc USB gui, khong chen RAW vao giua.
    if (diag_inflight)
    {
        if (DATN_USB_GetTxState() != 0U)
            return;
        diag_inflight = 0U;
        diag_frames_sent++;
    }

    // 1. Kiem tra doan USB truoc da truyen xong chua
    if (raw_inflight)
    {
        if (DATN_USB_GetTxState() != 0U)
        {
            usb_wait_polls++;
            return;
        }

        raw_inflight = 0;
        if (raw_tx_timing_active)
        {
            uint32_t wait_cycles = (uint32_t)(DWT->CYCCNT - raw_tx_accepted_cycle);
            raw_tx_pending_cycles += wait_cycles;
            // Moi chunk duoc do tai thoi diem TxState ve 0.
            // Thoi gian gom USB va do tre poll trong vong while(1).
            if (chunk_inflight_index < USB_RAW_CHUNK_COUNT)
                chunk_wait_current_us[chunk_inflight_index] =
                    wait_cycles / cpu_cycles_per_us;
            raw_tx_timing_active = 0U;
        }

        // Da hoan tat tat ca 4108 byte
        if (raw_offset >= USB_RAW_PACKET_SIZE)
        {
            // Bo dem van duoc giu cho den khi TxState=0, de USB DMA an toan.
            DATN_Timing_OnRawFinished(raw_source_id);
            if (raw_source_id == 0U)
            {
                bufferA_ready = 0U;
                processedA++;
            }
            else
            {
                bufferB_ready = 0U;
                processedB++;
            }

            raw_frames_sent++;
            raw_source = 0;
            return;
        }
    }

    // CHI gui DIAG sau khi da gui het mot frame RAW (ranh gioi khung).
    // Goi 54 byte gui 1 lan/giay; khong chen vao giua 4108 byte RAW.
    if (raw_source == 0)
    {
        uint32_t now = HAL_GetTick();
        /* Diagnostic is best effort; never delay a full RAW block. */
        if (!bufferA_ready && !bufferB_ready &&
            (uint32_t)(now - diag_last_tick) >= USB_DIAG_PERIOD_MS &&
            DATN_USB_GetTxState() == 0U)
        {
            DIAG_BuildPacket(now);
            uint8_t diag_status =
                CDC_Transmit_FS(usb_diag_packet, USB_DIAG_PACKET_SIZE);
            if (diag_status == USBD_OK)
            {
                diag_inflight = 1U;
                diag_last_tick = now;
                return;
            }
            if (diag_status == USBD_BUSY) usb_busy_count++;
            else usb_fail_count++;
        }
    }

    // 2. Neu chua co goi, tim buffer da day
    if (raw_source == 0)
    {
        if (!bufferA_ready && !bufferB_ready)
            return;

        // Chon buffer co so thu tu cu hon
        if (bufferA_ready &&
            (!bufferB_ready ||
             (int32_t)(bufferA_sequence -
                       bufferB_sequence) < 0))
        {
            raw_source = bufferA;
            raw_source_id = 0U;
            raw_current_seq = bufferA_sequence;
        }
        else
        {
            raw_source = bufferB;
            raw_source_id = 1U;
            raw_current_seq = bufferB_sequence;
        }

        // Buffer data was published before READY by TIM1 IRQ.
        __DMB();
        // ADC_ProcessBuffer(raw_source); // heavy work stays off IRQ
        raw_prep_cycles = 0U;
        raw_tx_pending_cycles = 0U;
        raw_tx_timing_active = 0U;
        chunk_inflight_index = 0U;
        for (uint8_t k = 0U; k < USB_RAW_CHUNK_COUNT; ++k)
            chunk_wait_current_us[k] = 0U;
        raw_offset = 0U;
        raw_crc = 0xFFFFU;
    }

    // 3. USB chua san sang thi thu lai o vong lap sau
    if (DATN_USB_GetTxState() != 0U)
    {
        usb_wait_polls++;
        return;
    }

    // 4. Xac dinh so byte can gui
    uint16_t remaining =
        (uint16_t)(USB_RAW_PACKET_SIZE - raw_offset);

    uint16_t length =
        (remaining > USB_TX_CHUNK_SIZE)
        ? USB_TX_CHUNK_SIZE
        : remaining;

    // CRC tam thoi, chi xac nhan neu USB nhan lenh truyen
    uint16_t next_crc = raw_crc;

    // 5. Do thoi gian tao bytes + CRC cho chunk (khong gom CDC_Transmit_FS).
    // Neu bi USB_BUSY va phai tao lai, CPU da chi phi nen van tinh.
    uint32_t prep_start_cycles = DWT->CYCCNT;
    // Duy nhat thay doi thuat toan: dong goi header + quet ADC RAM lien tiep.
    // Khong doi chunk size, CDC/TxState, buffer, DIAG hay winforms.
    RAW_BuildChunkFast(raw_offset, length, &next_crc);
    raw_prep_cycles += (uint32_t)(DWT->CYCCNT - prep_start_cycles);

    // 6. Yeu cau USB truyen doan du lieu
    uint8_t status =
        CDC_Transmit_FS(usb_raw_chunk, length);

    if (status == USBD_OK)
    {
        // index 0..4 duoc xac dinh boi offset TRUOC khi cap nhat.
        chunk_inflight_index = (uint8_t)(raw_offset / USB_TX_CHUNK_SIZE);
        // Chi cap nhat vi tri neu USB chap nhan lenh
        raw_offset += length;
        raw_crc = next_crc;
        raw_inflight = 1U;
        raw_tx_accepted_cycle = DWT->CYCCNT;
        raw_tx_timing_active = 1U;
    }
    else if (status == USBD_BUSY)
    {
        usb_busy_count++;
    }
    else
    {
        usb_fail_count++;
    }
}
static void LED_StatusTask(void)
{
    /* LEDs + diagnostic arithmetic do not need to run thousands of
     * times each second. Let the main loop service USB promptly. */
    static uint32_t last_ms = 0U;
    uint32_t now_ms = HAL_GetTick();
    if ((uint32_t)(now_ms - last_ms) < 20U) return;
    last_ms = now_ms;
    total_processed_samples = (processedA + processedB) * BUFFER_SAMPLES;
    sample_difference = (int32_t)(sample_count - total_processed_samples);
    uint8_t record_on =
        (sampling_state == SAMPLE_RUNNING ||
         sampling_state == SAMPLE_STOP_PENDING ||
         sampling_state == SAMPLE_DRAINING);

    if (dropped_sample_count > 0U ||
        buffer_overrun_count > 0U ||
        usb_fail_count > 0U)
    {
        led_error_latched = 1U;
    }

    // Active-low: LOW = sang
    HAL_GPIO_WritePin(
        GPIOC,
        LED_RECORD_Pin,
        record_on ? GPIO_PIN_RESET : GPIO_PIN_SET
    );

    HAL_GPIO_WritePin(
        GPIOC,
        LED_ERROR_Pin,
        led_error_latched ? GPIO_PIN_RESET : GPIO_PIN_SET
    );
}
/* USER CODE END 0 */

/**
  * @brief  The application entry point.
  * @retval int
  */
int main(void)
{

  /* USER CODE BEGIN 1 */

  /* USER CODE END 1 */

  /* MCU Configuration--------------------------------------------------------*/

  /* Reset of all peripherals, Initializes the Flash interface and the Systick. */
  HAL_Init();

  /* USER CODE BEGIN Init */

  /* USER CODE END Init */

  /* Configure the system clock */
  SystemClock_Config();

  /* USER CODE BEGIN SysInit */

  /* USER CODE END SysInit */

  /* Initialize all configured peripherals */
  MX_GPIO_Init();
  MX_DMA_Init();
  MX_TIM1_Init();
  MX_SPI1_Init();
  MX_USART1_UART_Init();
  MX_FATFS_Init();
  MX_USB_DEVICE_Init();
  /* USER CODE BEGIN 2 */

	__HAL_AFIO_REMAP_SWJ_NOJTAG();

    // Disable the old BUSY -> PA15 EXTI source completely.
    // PA15 remains a normal digital INPUT to check ADC readiness.
    HAL_NVIC_DisableIRQ(EXTI15_10_IRQn);
    EXTI->IMR &= ~GPIO_PIN_15;
    __HAL_GPIO_EXTI_CLEAR_IT(GPIO_PIN_15);
    GPIO_InitTypeDef busyInput = {0};
    busyInput.Pin = GPIO_PIN_15;
    busyInput.Mode = GPIO_MODE_INPUT;
    busyInput.Pull = GPIO_NOPULL;
    HAL_GPIO_Init(GPIOA, &busyInput);

    // Set TIM1 CH2 in frozen OC mode, without driving any pin.
    // PA9 remains the user project's AD7606 RESET GPIO.
    TIM1->CCER &= ~TIM_CCER_CC2E;
    TIM1->CCMR1 &= ~(TIM_CCMR1_CC2S | TIM_CCMR1_OC2M);
    TIM1->CCR2 = ADC_READ_CC2_TICKS;
    TIM1->SR = (uint16_t)(~TIM_SR_CC2IF);
    TIM1->DIER |= TIM_DIER_CC2IE;
    // Sampling IRQ must preempt USB/DMA: reduces time-axis jitter.
    HAL_NVIC_SetPriority(USB_LP_CAN1_RX0_IRQn, 1, 0);
    HAL_NVIC_SetPriority(DMA1_Channel4_IRQn, 2, 0);
    HAL_NVIC_SetPriority(TIM1_CC_IRQn, 0, 0);
    HAL_NVIC_EnableIRQ(TIM1_CC_IRQn);

	AD7606_reset();

	// Khoi tao CRC16
	/* CRC16 lookup table is constant in Flash: no init needed. */

	// Bat DWT cycle counter phuc vu do do tre buffer (Ngay 6 Buoc 7).
	DATN_Timing_Init();

	// Chua bat lay mau ADC
	sampling_state = SAMPLE_IDLE;

  /* USER CODE END 2 */

  /* Infinite loop */
  /* USER CODE BEGIN WHILE */
  while (1)
  {
    /* USER CODE END WHILE */

    /* USER CODE BEGIN 3 */
		
    // Xu ly lenh START/STOP trong main; IRQ chi lam viec nhe.
    Sampling_ControlTask();

    // Truyen RAW/DIAG; DRAINING van gui du buffer da day.
		USB_RAW_Task();
		LED_StatusTask();  // also updates slow diagnostic math at 50 Hz
			
  /* USER CODE END 3 */
	}
}
/**
  * @brief System Clock Configuration
  * @retval None
  */
void SystemClock_Config(void)
{
  RCC_OscInitTypeDef RCC_OscInitStruct = {0};
  RCC_ClkInitTypeDef RCC_ClkInitStruct = {0};
  RCC_PeriphCLKInitTypeDef PeriphClkInit = {0};

  /** Initializes the RCC Oscillators according to the specified parameters
  * in the RCC_OscInitTypeDef structure.
  */
  RCC_OscInitStruct.OscillatorType = RCC_OSCILLATORTYPE_HSE;
  RCC_OscInitStruct.HSEState = RCC_HSE_ON;
  RCC_OscInitStruct.HSEPredivValue = RCC_HSE_PREDIV_DIV1;
  RCC_OscInitStruct.HSIState = RCC_HSI_ON;
  RCC_OscInitStruct.PLL.PLLState = RCC_PLL_ON;
  RCC_OscInitStruct.PLL.PLLSource = RCC_PLLSOURCE_HSE;
  RCC_OscInitStruct.PLL.PLLMUL = RCC_PLL_MUL9;
  if (HAL_RCC_OscConfig(&RCC_OscInitStruct) != HAL_OK)
  {
    Error_Handler();
  }

  /** Initializes the CPU, AHB and APB buses clocks
  */
  RCC_ClkInitStruct.ClockType = RCC_CLOCKTYPE_HCLK|RCC_CLOCKTYPE_SYSCLK
                              |RCC_CLOCKTYPE_PCLK1|RCC_CLOCKTYPE_PCLK2;
  RCC_ClkInitStruct.SYSCLKSource = RCC_SYSCLKSOURCE_PLLCLK;
  RCC_ClkInitStruct.AHBCLKDivider = RCC_SYSCLK_DIV1;
  RCC_ClkInitStruct.APB1CLKDivider = RCC_HCLK_DIV2;
  RCC_ClkInitStruct.APB2CLKDivider = RCC_HCLK_DIV1;

  if (HAL_RCC_ClockConfig(&RCC_ClkInitStruct, FLASH_LATENCY_2) != HAL_OK)
  {
    Error_Handler();
  }
  PeriphClkInit.PeriphClockSelection = RCC_PERIPHCLK_USB;
  PeriphClkInit.UsbClockSelection = RCC_USBCLKSOURCE_PLL_DIV1_5;
  if (HAL_RCCEx_PeriphCLKConfig(&PeriphClkInit) != HAL_OK)
  {
    Error_Handler();
  }
}

/**
  * @brief SPI1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_SPI1_Init(void)
{

  /* USER CODE BEGIN SPI1_Init 0 */

  /* USER CODE END SPI1_Init 0 */

  /* USER CODE BEGIN SPI1_Init 1 */

  /* USER CODE END SPI1_Init 1 */
  /* SPI1 parameter configuration*/
  hspi1.Instance = SPI1;
  hspi1.Init.Mode = SPI_MODE_MASTER;
  hspi1.Init.Direction = SPI_DIRECTION_2LINES;
  hspi1.Init.DataSize = SPI_DATASIZE_8BIT;
  hspi1.Init.CLKPolarity = SPI_POLARITY_LOW;
  hspi1.Init.CLKPhase = SPI_PHASE_1EDGE;
  hspi1.Init.NSS = SPI_NSS_SOFT;
  hspi1.Init.BaudRatePrescaler = SPI_BAUDRATEPRESCALER_256;
  hspi1.Init.FirstBit = SPI_FIRSTBIT_MSB;
  hspi1.Init.TIMode = SPI_TIMODE_DISABLE;
  hspi1.Init.CRCCalculation = SPI_CRCCALCULATION_DISABLE;
  hspi1.Init.CRCPolynomial = 10;
  if (HAL_SPI_Init(&hspi1) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN SPI1_Init 2 */

  /* USER CODE END SPI1_Init 2 */

}

/**
  * @brief TIM1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_TIM1_Init(void)
{

  /* USER CODE BEGIN TIM1_Init 0 */

  /* USER CODE END TIM1_Init 0 */

  TIM_MasterConfigTypeDef sMasterConfig = {0};
  TIM_OC_InitTypeDef sConfigOC = {0};
  TIM_BreakDeadTimeConfigTypeDef sBreakDeadTimeConfig = {0};

  /* USER CODE BEGIN TIM1_Init 1 */

  /* USER CODE END TIM1_Init 1 */
  htim1.Instance = TIM1;
  htim1.Init.Prescaler = 0;
  htim1.Init.CounterMode = TIM_COUNTERMODE_UP;
  htim1.Init.Period = 2399;
  htim1.Init.ClockDivision = TIM_CLOCKDIVISION_DIV1;
  htim1.Init.RepetitionCounter = 0;
  htim1.Init.AutoReloadPreload = TIM_AUTORELOAD_PRELOAD_DISABLE;
  if (HAL_TIM_PWM_Init(&htim1) != HAL_OK)
  {
    Error_Handler();
  }
  sMasterConfig.MasterOutputTrigger = TIM_TRGO_RESET;
  sMasterConfig.MasterSlaveMode = TIM_MASTERSLAVEMODE_DISABLE;
  if (HAL_TIMEx_MasterConfigSynchronization(&htim1, &sMasterConfig) != HAL_OK)
  {
    Error_Handler();
  }
  sConfigOC.OCMode = TIM_OCMODE_PWM1;
  sConfigOC.Pulse = 72;
  sConfigOC.OCPolarity = TIM_OCPOLARITY_HIGH;
  sConfigOC.OCNPolarity = TIM_OCNPOLARITY_HIGH;
  sConfigOC.OCFastMode = TIM_OCFAST_DISABLE;
  sConfigOC.OCIdleState = TIM_OCIDLESTATE_RESET;
  sConfigOC.OCNIdleState = TIM_OCNIDLESTATE_RESET;
  if (HAL_TIM_PWM_ConfigChannel(&htim1, &sConfigOC, TIM_CHANNEL_1) != HAL_OK)
  {
    Error_Handler();
  }
  sBreakDeadTimeConfig.OffStateRunMode = TIM_OSSR_DISABLE;
  sBreakDeadTimeConfig.OffStateIDLEMode = TIM_OSSI_DISABLE;
  sBreakDeadTimeConfig.LockLevel = TIM_LOCKLEVEL_OFF;
  sBreakDeadTimeConfig.DeadTime = 0;
  sBreakDeadTimeConfig.BreakState = TIM_BREAK_DISABLE;
  sBreakDeadTimeConfig.BreakPolarity = TIM_BREAKPOLARITY_HIGH;
  sBreakDeadTimeConfig.AutomaticOutput = TIM_AUTOMATICOUTPUT_DISABLE;
  if (HAL_TIMEx_ConfigBreakDeadTime(&htim1, &sBreakDeadTimeConfig) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN TIM1_Init 2 */

  /* USER CODE END TIM1_Init 2 */
  HAL_TIM_MspPostInit(&htim1);

}

/**
  * @brief USART1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_USART1_UART_Init(void)
{

  /* USER CODE BEGIN USART1_Init 0 */

  /* USER CODE END USART1_Init 0 */

  /* USER CODE BEGIN USART1_Init 1 */

  /* USER CODE END USART1_Init 1 */
  huart1.Instance = USART1;
  huart1.Init.BaudRate = 921600;
  huart1.Init.WordLength = UART_WORDLENGTH_8B;
  huart1.Init.StopBits = UART_STOPBITS_1;
  huart1.Init.Parity = UART_PARITY_NONE;
  huart1.Init.Mode = UART_MODE_TX_RX;
  huart1.Init.HwFlowCtl = UART_HWCONTROL_NONE;
  huart1.Init.OverSampling = UART_OVERSAMPLING_16;
  if (HAL_UART_Init(&huart1) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN USART1_Init 2 */

  /* USER CODE END USART1_Init 2 */

}

/**
  * Enable DMA controller clock
  */
static void MX_DMA_Init(void)
{

  /* DMA controller clock enable */
  __HAL_RCC_DMA1_CLK_ENABLE();

  /* DMA interrupt init */
  /* DMA1_Channel4_IRQn interrupt configuration */
  HAL_NVIC_SetPriority(DMA1_Channel4_IRQn, 2, 0);
  HAL_NVIC_EnableIRQ(DMA1_Channel4_IRQn);

}

/**
  * @brief GPIO Initialization Function
  * @param None
  * @retval None
  */
static void MX_GPIO_Init(void)
{
  GPIO_InitTypeDef GPIO_InitStruct = {0};
  /* USER CODE BEGIN MX_GPIO_Init_1 */

  /* USER CODE END MX_GPIO_Init_1 */

  /* GPIO Ports Clock Enable */
  __HAL_RCC_GPIOC_CLK_ENABLE();
  __HAL_RCC_GPIOD_CLK_ENABLE();
  __HAL_RCC_GPIOA_CLK_ENABLE();
  __HAL_RCC_GPIOB_CLK_ENABLE();

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(GPIOC, LED_RECORD_Pin|LED_ERROR_Pin, GPIO_PIN_SET);

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(GPIOB, SD_CS_Pin|RD_Pin, GPIO_PIN_SET);

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(Reset_GPIO_Port, Reset_Pin, GPIO_PIN_RESET);

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(CS_GPIO_Port, CS_Pin, GPIO_PIN_SET);

  /*Configure GPIO pin : SD_CD_Pin */
  GPIO_InitStruct.Pin = SD_CD_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_INPUT;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  HAL_GPIO_Init(SD_CD_GPIO_Port, &GPIO_InitStruct);

  /*Configure GPIO pins : LED_RECORD_Pin LED_ERROR_Pin */
  GPIO_InitStruct.Pin = LED_RECORD_Pin|LED_ERROR_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_LOW;
  HAL_GPIO_Init(GPIOC, &GPIO_InitStruct);

  /*Configure GPIO pins : PA0 PA1 PA2 PA3
                           PA4 PA5 PA6 PA7
                           PA15 */
  GPIO_InitStruct.Pin = GPIO_PIN_0|GPIO_PIN_1|GPIO_PIN_2|GPIO_PIN_3
                          |GPIO_PIN_4|GPIO_PIN_5|GPIO_PIN_6|GPIO_PIN_7
                          |GPIO_PIN_15;
  GPIO_InitStruct.Mode = GPIO_MODE_INPUT;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  HAL_GPIO_Init(GPIOA, &GPIO_InitStruct);

  /*Configure GPIO pins : SD_CS_Pin RD_Pin */
  GPIO_InitStruct.Pin = SD_CS_Pin|RD_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_HIGH;
  HAL_GPIO_Init(GPIOB, &GPIO_InitStruct);

  /*Configure GPIO pins : PB10 PB11 PB12 PB13
                           PB14 PB15 PB8 PB9 */
  GPIO_InitStruct.Pin = GPIO_PIN_10|GPIO_PIN_11|GPIO_PIN_12|GPIO_PIN_13
                          |GPIO_PIN_14|GPIO_PIN_15|GPIO_PIN_8|GPIO_PIN_9;
  GPIO_InitStruct.Mode = GPIO_MODE_INPUT;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  HAL_GPIO_Init(GPIOB, &GPIO_InitStruct);

  /*Configure GPIO pins : Reset_Pin CS_Pin */
  GPIO_InitStruct.Pin = Reset_Pin|CS_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_HIGH;
  HAL_GPIO_Init(GPIOA, &GPIO_InitStruct);

  /* USER CODE BEGIN MX_GPIO_Init_2 */

  /* USER CODE END MX_GPIO_Init_2 */
}

/* USER CODE BEGIN 4 */

/* USER CODE END 4 */

/**
  * @brief  This function is executed in case of error occurrence.
  * @retval None
  */
void Error_Handler(void)
{
  /* USER CODE BEGIN Error_Handler_Debug */
  /* User can add his own implementation to report the HAL error return state */
  __disable_irq();
  while (1)
  {
  }
  /* USER CODE END Error_Handler_Debug */
}
#ifdef USE_FULL_ASSERT
/**
  * @brief  Reports the name of the source file and the source line number
  *         where the assert_param error has occurred.
  * @param  file: pointer to the source file name
  * @param  line: assert_param error line source number
  * @retval None
  */
void assert_failed(uint8_t *file, uint32_t line)
{
  /* USER CODE BEGIN 6 */
  /* User can add his own implementation to report the file name and line number,
     ex: printf("Wrong parameters value: file %s on line %d\r\n", file, line) */
  /* USER CODE END 6 */
}
#endif /* USE_FULL_ASSERT */
