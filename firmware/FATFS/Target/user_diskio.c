/* USER CODE BEGIN Header */
/**
 ******************************************************************************
  * @file    user_diskio.c
  * @brief   This file includes a diskio driver skeleton to be completed by the user.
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

#ifdef USE_OBSOLETE_USER_CODE_SECTION_0
/*
 * Warning: the user section 0 is no more in use (starting from CubeMx version 4.16.0)
 * To be suppressed in the future.
 * Kept to ensure backward compatibility with previous CubeMx versions when
 * migrating projects.
 * User code previously added there should be copied in the new user sections before
 * the section contents can be deleted.
 */
/* USER CODE BEGIN 0 */
/* USER CODE END 0 */
#endif

/* USER CODE BEGIN DECL */

/* Includes ------------------------------------------------------------------*/
#include <string.h>
#include "ff_gen_drv.h"
#include "main.h"
#define CMD0    0// byte dua the vao trang thai cho(idle)
#define CMD8    8// kiem tra the
#define CMD55   55// cmd55 va acmd41 dung de dua the thoat khoi trang thai cho(idle)
#define ACMD41  41
#define CMD58   58//doc orc, kiem tra the
#define CMD17 17 
static uint8_t sd_is_sdhc = 0;
/* Private typedef -----------------------------------------------------------*/
/* Private define ------------------------------------------------------------*/
extern SPI_HandleTypeDef hspi1;
/* Private variables ---------------------------------------------------------*/
/* Disk status */
static volatile DSTATUS Stat = STA_NOINIT;
volatile uint8_t sd_debug_step = 0;
volatile uint8_t sd_cmd0_response = 0xFF;
volatile uint8_t sd_spi_remap_ok = 0;
volatile uint32_t sd_spi_fail_count = 0;
volatile uint8_t sd_card_detect = 2;
//chon the nho
static void SD_Select(void){
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_0,0);
}
//bo chon the nho
static void SD_Deselect(void){
	uint8_t dummy = 0xFF;
	uint8_t rx;
	
	HAL_GPIO_WritePin(GPIOB, GPIO_PIN_0,1);
	
	HAL_SPI_TransmitReceive(&hspi1, &dummy, &rx, 1, 100);
}
//full_duplex
static uint8_t SD_txrxbyte(uint8_t tx){
	uint8_t rx = 0xFF;

    HAL_StatusTypeDef status;

    status = HAL_SPI_TransmitReceive(
        &hspi1, &tx, &rx, 1, 100
    );

    if(status != HAL_OK)
    {
        sd_spi_fail_count++;
    }

    return rx;
}
//gui du lieu khoi dong the
static uint8_t SD_SendCMD(uint8_t cmd, uint32_t arg, uint8_t crc)
{
    uint8_t response;
    uint8_t retry = 10;

    /* Chon the */
		SD_Select();

		/* Gui 8 xung clock bo sung */
		SD_txrxbyte(0xFF);

		/* Gui command */
		SD_txrxbyte(0x40 | cmd);

    /* Argument 32 bit, gui byte cao truoc */
		//dich bit de lay bit cao truoc
    SD_txrxbyte((uint8_t)(arg >> 24));
    SD_txrxbyte((uint8_t)(arg >> 16));
    SD_txrxbyte((uint8_t)(arg >> 8));
    SD_txrxbyte((uint8_t)arg);

    /* CRC */
    SD_txrxbyte(crc);

    /* Cho the tra response */
    do
    {
        response = SD_txrxbyte(0xFF);//1000 0000
        retry--;
    }
    while((response & 0x80) && retry);

    return response;
}

static uint8_t SD_wait(uint32_t timeout){
		//luu thoi diem bat dau cho
		uint32_t start = HAL_GetTick();
		
		do{
			
			if(SD_txrxbyte(0xFF) == 0xFF){
					return 1;// the san sang
			}
			//khi qua thoi gian
		}while((HAL_GetTick() - start) < timeout);
		return 0;// het thoi gian, xem lai the
}

static uint8_t SD_writeblock(const uint8_t *buff, uint32_t sector){
	uint8_t response;
	uint32_t address;
	
	//xac dinh sector cua the
	if(sd_is_sdhc){
		address = sector;
	}else{
		address = sector * 512;
	}
	
	//gui smd24
	response = SD_SendCMD(24, address, 0x01);
	
	if(response != 0x00){
		SD_Deselect();
		return 0;
	}
	
	//gui clock
	SD_txrxbyte(0xFE);
	
	//bat dau ghi 512byte
	for(int i = 0; i< 512; i++){
		SD_txrxbyte(buff[i]);
	}
	//ghi 2 byte 0xFF cho dung dinh dang clock
	SD_txrxbyte(0xFF);
	SD_txrxbyte(0xFF);
	
	response = SD_txrxbyte(0xFF);
	// xem xet the nhan du lieu
	if((response & 0x1F) !=0x05){
		SD_Deselect();
		return 0;
	}
	// cho the flash
	if(!SD_wait(500)){
		SD_Deselect();
		return 0;
	}
	
	SD_Deselect();
	return 1;
}

static uint8_t SD_ReadBlock(uint8_t *buff, uint32_t sector)
{
    uint8_t response;
    uint8_t token;
    uint32_t address;
    uint32_t start_time;

    /* Tinh dia chi */
    if(sd_is_sdhc)
    {
        address = sector;
    }
    else
    {
        address = sector * 512;
    }

    /* Gui lenh doc 1 block */
    response = SD_SendCMD(CMD17, address, 0x01);

    if(response != 0x00)
    {
        SD_Deselect();
        return 0;
    }

    /* Cho data token 0xFE */
    start_time = HAL_GetTick();

    do
    {
        token = SD_txrxbyte(0xFF);

        if(token == 0xFE)
        {
            break;
        }

    } while((HAL_GetTick() - start_time) < 200);

    /* Khong nhan duoc token */
    if(token != 0xFE)
    {
        SD_Deselect();
        return 0;
    }

    /* Doc 512 byte */
    for(int i = 0; i < 512; i++)
    {
        buff[i] = SD_txrxbyte(0xFF);
    }

    /* Doc bo 2 byte CRC */
    SD_txrxbyte(0xFF);
    SD_txrxbyte(0xFF);

    SD_Deselect();

    return 1;
}
/* USER CODE END DECL */

/* Private function prototypes -----------------------------------------------*/
DSTATUS USER_initialize (BYTE pdrv);
DSTATUS USER_status (BYTE pdrv);
DRESULT USER_read (BYTE pdrv, BYTE *buff, DWORD sector, UINT count);
#if _USE_WRITE == 1
  DRESULT USER_write (BYTE pdrv, const BYTE *buff, DWORD sector, UINT count);
#endif /* _USE_WRITE == 1 */
#if _USE_IOCTL == 1
  DRESULT USER_ioctl (BYTE pdrv, BYTE cmd, void *buff);
#endif /* _USE_IOCTL == 1 */

Diskio_drvTypeDef  USER_Driver =
{
  USER_initialize,
  USER_status,
  USER_read,
#if  _USE_WRITE
  USER_write,
#endif  /* _USE_WRITE == 1 */
#if  _USE_IOCTL == 1
  USER_ioctl,
#endif /* _USE_IOCTL == 1 */
};

/* Private functions ---------------------------------------------------------*/

/**
  * @brief  Initializes a Drive
  * @param  pdrv: Physical drive number (0..)
  * @retval DSTATUS: Operation status
  */
DSTATUS USER_initialize (
	BYTE pdrv           /* Physical drive nmuber to identify the drive */
)
{
  /* USER CODE BEGIN INIT */
    uint8_t response;
    uint8_t r7[4];
    uint8_t ocr[4];
    uint32_t start_time;

    /* chon drive 0 */
    if(pdrv != 0)
        return STA_NOINIT;

    Stat = STA_NOINIT;
    sd_is_sdhc = 0;

    /* cho 10ms cho the on dinh nguon */
    HAL_Delay(10);
		sd_card_detect = HAL_GPIO_ReadPin(GPIOC, GPIO_PIN_13);
		sd_spi_remap_ok =
    (AFIO->MAPR & AFIO_MAPR_SPI1_REMAP) ? 1 : 0;
    /* cs = 1
			cap it nhat 74clock(o day l� 80)*/

    HAL_GPIO_WritePin(GPIOB, GPIO_PIN_0, 1);

    for(int i = 0; i < 10; i++)
    {
        SD_txrxbyte(0xFF);
    }

    /*
       10 byte � 8 bit = 80 clock
       80 > 74 clock y�u cau
    */


    /* cmd0: dua the v�o idle*/

    sd_debug_step = 1;

		response = SD_SendCMD(CMD0, 0x00000000, 0x95);

		sd_cmd0_response = response;
		sd_debug_step = 2;

		SD_Deselect();

		if(response != 0x01)
		{
			return Stat;
		}


    /* cmd8: kiem tra the */

    response = SD_SendCMD(CMD8, 0x000001AA, 0x87);

    if(response != 0x01)
    {
        SD_Deselect();
        return Stat;
    }

    /* CMD8 c� th�m 4 byte response R7 */
    for(int i = 0; i < 4; i++)
    {
        r7[i] = SD_txrxbyte(0xFF);
    }

    SD_Deselect();

    /* kiem tra xem da dung loai the chua */
    if((r7[2] != 0x01) || (r7[3] != 0xAA))
    {
        return Stat;
    }


    /* cmd55 va acmd41 dua the thoat khoi idle  */

    start_time = HAL_GetTick();

    do
    {
        /* CMD55 b�o command tiep theo l� ACMD */
        response = SD_SendCMD(CMD55, 0x00000000, 0x01);
        SD_Deselect();

        if(response > 0x01)
        {
            return Stat;
        }

        /* ACMD41 voi HCS = 1 */
        response = SD_SendCMD(ACMD41, 0x40000000, 0x01);
        SD_Deselect();

        if(response == 0x00)
        {
            break;
        }

    } while((HAL_GetTick() - start_time) < 1000);


    if(response != 0x00)
    {
        return Stat;
    }


    /*cmd58: kiem tra orc*/

    response = SD_SendCMD(CMD58, 0x00000000, 0x01);

    if(response != 0x00)
    {
        SD_Deselect();
        return Stat;
    }

    for(int i = 0; i < 4; i++)
    {
        ocr[i] = SD_txrxbyte(0xFF);
    }

    SD_Deselect();

    /* CCS = bit 6 cua byte orc dau tien */
    if(ocr[0] & 0x40)
    {
        sd_is_sdhc = 1;
    }


    /*khoi tao thanh cong */

    Stat = 0;

    return Stat;
  /* USER CODE END INIT */
}

/**
  * @brief  Gets Disk Status
  * @param  pdrv: Physical drive number (0..)
  * @retval DSTATUS: Operation status
  */
DSTATUS USER_status (
	BYTE pdrv       /* Physical drive number to identify the drive */
)
{
  /* USER CODE BEGIN STATUS */
     if(pdrv != 0)
    {
        return STA_NOINIT;
    }

    return Stat;
  /* USER CODE END STATUS */
}

/**
  * @brief  Reads Sector(s)
  * @param  pdrv: Physical drive number (0..)
  * @param  *buff: Data buffer to store read data
  * @param  sector: Sector address (LBA)
  * @param  count: Number of sectors to read (1..128)
  * @retval DRESULT: Operation result
  */
DRESULT USER_read (
	BYTE pdrv,      /* Physical drive nmuber to identify the drive */
	BYTE *buff,     /* Data buffer to store read data */
	DWORD sector,   /* Sector address in LBA */
	UINT count      /* Number of sectors to read */
)
{
  /* USER CODE BEGIN READ */
		if(pdrv != 0)
    {
        return RES_PARERR;
    }

    if(Stat & STA_NOINIT)
    {
        return RES_NOTRDY;
    }

    if(count == 0)
    {
        return RES_PARERR;
    }

    for(UINT i = 0; i < count; i++)
    {
        if(!SD_ReadBlock(buff, sector))
        {
            return RES_ERROR;
        }

        buff += 512;
        sector++;
    }

    return RES_OK;
  /* USER CODE END READ */
}

/**
  * @brief  Writes Sector(s)
  * @param  pdrv: Physical drive number (0..)
  * @param  *buff: Data to be written
  * @param  sector: Sector address (LBA)
  * @param  count: Number of sectors to write (1..128)
  * @retval DRESULT: Operation result
  */
#if _USE_WRITE == 1
DRESULT USER_write (
	BYTE pdrv,          /* Physical drive nmuber to identify the drive */
	const BYTE *buff,   /* Data to be written */
	DWORD sector,       /* Sector address in LBA */
	UINT count          /* Number of sectors to write */
)
{
  /* USER CODE BEGIN WRITE */
  /* USER CODE HERE */
		/*The chua duoc khoi tao*/
		 /* Chi ho tro drive 0 */
    if(pdrv != 0)
    {
        return RES_PARERR;
    }

    /* The chua duoc khoi tao */
    if(Stat & STA_NOINIT)
    {
        return RES_NOTRDY;
    }

    /* count khong hop le */
    if(count == 0)
    {
        return RES_PARERR;
    }

    /* Ghi tung sector */
    for(UINT i = 0; i < count; i++)
    {
        if(!SD_writeblock(buff, sector))
        {
            return RES_ERROR;
        }

        buff += 512;
        sector++;
    }

    return RES_OK;
  /* USER CODE END WRITE */
}
#endif /* _USE_WRITE == 1 */

/**
  * @brief  I/O control operation
  * @param  pdrv: Physical drive number (0..)
  * @param  cmd: Control code
  * @param  *buff: Buffer to send/receive control data
  * @retval DRESULT: Operation result
  */
#if _USE_IOCTL == 1
DRESULT USER_ioctl (
	BYTE pdrv,      /* Physical drive nmuber (0..) */
	BYTE cmd,       /* Control code */
	void *buff      /* Buffer to send/receive control data */
)
{
  /* USER CODE BEGIN IOCTL */
   if(pdrv != 0)
        return RES_PARERR;

    if(Stat & STA_NOINIT)
        return RES_NOTRDY;

    switch(cmd)
    {
        case CTRL_SYNC:
        {
            SD_Select();

            if(SD_wait(500))
            {
                SD_Deselect();
                return RES_OK;
            }

            SD_Deselect();
            return RES_ERROR;
        }

        case GET_SECTOR_SIZE:
        {
            *(WORD *)buff = 512;
            return RES_OK;
        }

        default:
            return RES_PARERR;
    }
  /* USER CODE END IOCTL */
}
#endif /* _USE_IOCTL == 1 */

