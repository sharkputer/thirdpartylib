-- --------------------------------------------------------
-- 호스트:                          192.168.219.15
-- 서버 버전:                        10.5.8-MariaDB - mariadb.org binary distribution
-- 서버 OS:                        Win64
-- HeidiSQL 버전:                  11.3.0.6295
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- ictsk_cudo 데이터베이스 구조 내보내기
CREATE DATABASE IF NOT EXISTS `ictsk_cudo` /*!40100 DEFAULT CHARACTER SET utf8 */;
USE `ictsk_cudo`;

-- 이벤트 ictsk_cudo.EV_INSERT_EVENT 구조 내보내기
DELIMITER //
CREATE EVENT `EV_INSERT_EVENT` ON SCHEDULE EVERY '0 1' DAY_HOUR STARTS '2020-10-16 17:09:10' ON COMPLETION PRESERVE ENABLE DO INSERT INTO tb_event_info_hourly ( site_id, REG_DATE_TIME, cnt1, cnt2, cnt3,cnt4,cnt5,cnt6,cnt7,cnt8)
		SELECT 
			SITE_ID AS site_id
			,DATE_FORMAT(REG_DATE_TIME,'%Y-%m-%d %H:00:00') as REG_DATE_TIME
		   ,IFNULL(sum(case when event_type_id ='001' then 1 else 0 end),0) as cnt1
			,IFNULL(sum(case when event_type_id ='001' and event_status_cd = '002'  then 1 else 0 end),0) as cnt2
		   ,IFNULL(sum(case when event_type_id ='001' and event_status_cd = '001'  then 1 else 0 end),0) as cnt3
		   ,IFNULL(sum(case when event_type_id ='001' and ACCURACY_TYPE_CD = '001'  then 1 else 0 end),0) as cnt4
		   ,IFNULL(sum(case when event_type_id ='001' and ACCURACY_TYPE_CD = '002'  then 1 else 0 end),0) as cnt5
		   ,IFNULL(sum(case when event_type_id ='001' and INACCURACY_CD = '007'  then 1 else 0 end),0) as cnt6
		   ,IFNULL(sum(case when event_type_id ='001' and INACCURACY_CD != '007'  then 1 else 0 end),0) as cnt7
		   ,IFNULL(sum(case when event_type_id ='003' and company_cd  = '010'  then 1 else 0 end),0) as cnt8
		FROM tb_event_info
		WHERE REG_DATE_TIME BETWEEN date_format(date_add(now(), interval -1 DAY),'%Y-%m-%d') and CONCAT(date_format(date_add(now(), interval -1 DAY),'%Y-%m-%d'), ' 23:59:59') 
		AND del_yn = 'N'
		AND enf_step_cd = '002'
		GROUP BY SITE_ID, DATE_FORMAT(REG_DATE_TIME,'%Y-%m-%d %H:00:00')
		ORDER BY site_id asc,REG_DATE_TIME ASC//
DELIMITER ;

-- 이벤트 ictsk_cudo.EV_INSERT_PEOPLE 구조 내보내기
DELIMITER //
CREATE EVENT `EV_INSERT_PEOPLE` ON SCHEDULE EVERY '0 1' DAY_HOUR STARTS '2020-08-28 17:18:22' ON COMPLETION PRESERVE ENABLE DO INSERT INTO tb_people_cnt_info_hourly ( site_id, date_time, forward_cnt, backward_cnt, COMPANY_CD)
	SELECT 
		houn.SITE_ID AS site_id
		,DATE_FORMAT(houn.date_time,'%Y-%m-%d %H:00:00') as date_time
		,SUM(houn.FORWARD_COUNT)	 								AS forward_cnt
		,SUM(houn.BACKWARD_COUNT)	 								AS backward_cnt
		,'005'															AS COMPANY_CD
	FROM tb_people_cnt_info houn
	INNER JOIN tb_site_info site ON(site.site_id = houn.site_id) 
	where houn.date_time BETWEEN date_format(date_add(now(), interval -1 DAY),'%Y-%m-%d') and CONCAT(date_format(date_add(now(), interval -1 DAY),'%Y-%m-%d'), ' 23:59:59') 
	and houn.company_cd = '005'
	GROUP BY houn.SITE_ID, DATE_FORMAT(houn.date_time,'%Y-%m-%d %H:00:00')
	ORDER BY houn.site_id asc,houn.date_time ASC//
DELIMITER ;

-- 이벤트 ictsk_cudo.EV_UPDATE_DEVICE 구조 내보내기
DELIMITER //
CREATE EVENT `EV_UPDATE_DEVICE` ON SCHEDULE EVERY 5 MINUTE STARTS '2020-09-04 14:47:59' ON COMPLETION NOT PRESERVE ENABLE DO UPDATE tb_device_info
		SET  DEVICE_CON_STATUS_CD = '001', DEVICE_DISP_STATUS = NULL, TRAFFIC_LIGHT = NULL
		where MOD_DATE_TIME < date_format(date_add(now(), INTERVAL -5 MINUTE),'%Y-%m-%d %H:%i:%s')//
DELIMITER ;

-- 테이블 ictsk_cudo.tb_color_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_color_cd` (
  `COLOR_CD` varchar(3) NOT NULL COMMENT '색상코드',
  `COLOR_NAME` varchar(30) DEFAULT NULL COMMENT '코드명',
  PRIMARY KEY (`COLOR_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='색상코드';

-- 테이블 데이터 ictsk_cudo.tb_color_cd:~9 rows (대략적) 내보내기
DELETE FROM `tb_color_cd`;
/*!40000 ALTER TABLE `tb_color_cd` DISABLE KEYS */;
INSERT INTO `tb_color_cd` (`COLOR_CD`, `COLOR_NAME`) VALUES
	('001', '검정색'),
	('002', '흰색'),
	('003', '노랑색'),
	('004', '빨강색'),
	('005', '녹색'),
	('006', '파랑색'),
	('007', '심홍색'),
	('008', '밝은파랑'),
	('009', '회색');
/*!40000 ALTER TABLE `tb_color_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_company_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_company_cd` (
  `COMPANY_CD` varchar(3) NOT NULL COMMENT '회사코드',
  `COMPANY_NAME` varchar(30) DEFAULT NULL COMMENT '코드명',
  PRIMARY KEY (`COMPANY_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='회사코드';

-- 테이블 데이터 ictsk_cudo.tb_company_cd:~18 rows (대략적) 내보내기
DELETE FROM `tb_company_cd`;
/*!40000 ALTER TABLE `tb_company_cd` DISABLE KEYS */;
INSERT INTO `tb_company_cd` (`COMPANY_CD`, `COMPANY_NAME`) VALUES
	('001', '서경산업'),
	('002', '인콘'),
	('003', '트루엔'),
	('004', '한화테크윈'),
	('005', '쿠도'),
	('006', '포스테크'),
	('007', '시범사업'),
	('008', '동양200만'),
	('009', '동양500만'),
	('010', '패스넷'),
	('011', '뉴코리아'),
	('012', '본사업'),
	('013', '알리자'),
	('014', '컴파일테크놀러지'),
	('015', '아이브스'),
	('016', '삼성전자'),
	('017', '대한계전'),
	('018', '우담라이팅');
/*!40000 ALTER TABLE `tb_company_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_device_con_status_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_device_con_status_cd` (
  `DEVICE_CON_STATUS_CD` varchar(3) NOT NULL COMMENT '장비연결상태코드',
  `DEVICE_CON_STATUS_NAME` varchar(30) DEFAULT NULL COMMENT '코드명',
  PRIMARY KEY (`DEVICE_CON_STATUS_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- 테이블 데이터 ictsk_cudo.tb_device_con_status_cd:~6 rows (대략적) 내보내기
DELETE FROM `tb_device_con_status_cd`;
/*!40000 ALTER TABLE `tb_device_con_status_cd` DISABLE KEYS */;
INSERT INTO `tb_device_con_status_cd` (`DEVICE_CON_STATUS_CD`, `DEVICE_CON_STATUS_NAME`) VALUES
	('0', '정지'),
	('000', '연결준비'),
	('001', '연결안됨'),
	('002', '연결중'),
	('003', '정상연결'),
	('1', '동작중');
/*!40000 ALTER TABLE `tb_device_con_status_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_device_info 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_device_info` (
  `DEVICE_ID` int(11) NOT NULL AUTO_INCREMENT COMMENT '장비아이디',
  `SITE_ID` varchar(10) NOT NULL COMMENT '사이트아이디',
  `DEVICE_TYPE_CD` varchar(3) NOT NULL COMMENT '장비타입코드',
  `DEVICE_IP` varchar(15) DEFAULT NULL COMMENT '장비아이피',
  `DEVICE_PORT` int(11) DEFAULT NULL COMMENT '장비포트',
  `DEVICE_CON_ID` varchar(30) DEFAULT NULL COMMENT '장비연결아이디',
  `DEVICE_CON_PWD` varchar(30) DEFAULT NULL COMMENT '장비연결패스워드',
  `DEVICE_CON_STATUS_CD` varchar(3) DEFAULT NULL COMMENT '장비연결상태코드',
  `DEVICE_NAME` varchar(100) DEFAULT NULL COMMENT '장비명',
  `COMPANY_CD` varchar(3) NOT NULL COMMENT '회사코드',
  `MODEL_NAME` varchar(30) NOT NULL COMMENT '모델명',
  `ENF_TYPE_CD` varchar(3) DEFAULT NULL COMMENT '단속타입코드',
  `DEVICE_GUID` varchar(50) DEFAULT NULL COMMENT '장비GUID',
  `LED_WORD_ID` int(11) DEFAULT NULL COMMENT '전광판문구코드',
  `AUDIO_ID` int(11) DEFAULT NULL COMMENT '음성안내ID',
  `SERVER_ID` int(11) DEFAULT NULL COMMENT '장비가 속한 서버ID',
  `BUSINESS_ID` int(11) DEFAULT NULL COMMENT '사업코드',
  `INSTALL_DATETIME` datetime DEFAULT NULL COMMENT '설치일자',
  `REG_USER_ID` varchar(30) NOT NULL COMMENT '등록자아이디',
  `REG_DATE_TIME` datetime NOT NULL DEFAULT current_timestamp() COMMENT '등록일자',
  `MOD_USER_ID` varchar(30) DEFAULT NULL COMMENT '수정아이디',
  `MOD_DATE_TIME` datetime DEFAULT NULL COMMENT '수정일자',
  `LED_TYPE` varchar(3) DEFAULT NULL,
  `RTSP_URL_MAIN` varchar(100) DEFAULT NULL,
  `RTSP_URL_SUB` varchar(100) DEFAULT NULL,
  `DEVICE_SIZE` varchar(15) DEFAULT NULL,
  `AMOUNT` int(11) DEFAULT NULL,
  `INTERVAL1` varchar(15) DEFAULT NULL,
  `DIM_YN` varchar(1) DEFAULT NULL,
  `DIM_CNT` varchar(11) DEFAULT NULL,
  `FLASH_YN` varchar(1) DEFAULT NULL,
  `FLASH_CNT` varchar(11) DEFAULT NULL,
  `DEVICE_DISP_STATUS` varchar(20) DEFAULT NULL,
  `HORIZONTAL` int(4) DEFAULT NULL,
  `VERTICAL` int(4) DEFAULT NULL,
  `TRAFFIC_LIGHT` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`DEVICE_ID`),
  KEY `FK_COMPANY_CD_DEVICE` (`COMPANY_CD`),
  KEY `FK_DEVICE_TYPE_CD_DEVICE` (`DEVICE_TYPE_CD`),
  KEY `FK_SITE_ID_DEVICE` (`SITE_ID`),
  KEY `FK_ENF_TYPE_CD_DEVICE` (`ENF_TYPE_CD`),
  KEY `FK_REG_USER_ID_DEVICE` (`REG_USER_ID`),
  KEY `FK_MOD_USER_ID_DEVICE` (`MOD_USER_ID`),
  KEY `FK_BUSINESS_ID_DEVICE` (`BUSINESS_ID`),
  KEY `FK_LED_WORD_ID_DEVICE` (`LED_WORD_ID`),
  KEY `FK_SERVER_ID_DEVICE` (`SERVER_ID`),
  KEY `FK_DEVICE_CON_STATUS_CD_DEVICE` (`DEVICE_CON_STATUS_CD`),
  CONSTRAINT `FK_COMPANY_CD_DEVICE` FOREIGN KEY (`COMPANY_CD`) REFERENCES `tb_company_cd` (`COMPANY_CD`),
  CONSTRAINT `FK_DEVICE_CON_STATUS_CD_DEVICE` FOREIGN KEY (`DEVICE_CON_STATUS_CD`) REFERENCES `tb_device_con_status_cd` (`DEVICE_CON_STATUS_CD`),
  CONSTRAINT `FK_DEVICE_TYPE_CD_DEVICE` FOREIGN KEY (`DEVICE_TYPE_CD`) REFERENCES `tb_device_type_cd` (`DEVICE_TYPE_CD`),
  CONSTRAINT `FK_ENF_TYPE_CD_DEVICE` FOREIGN KEY (`ENF_TYPE_CD`) REFERENCES `tb_enf_type_cd` (`ENF_TYPE_CD`),
  CONSTRAINT `FK_LED_WORD_ID_DEVICE` FOREIGN KEY (`LED_WORD_ID`) REFERENCES `tb_led_word_info` (`LED_WORD_ID`),
  CONSTRAINT `FK_SERVER_ID_DEVICE` FOREIGN KEY (`SERVER_ID`) REFERENCES `tb_server_info` (`SERVER_ID`)
) ENGINE=InnoDB AUTO_INCREMENT=315 DEFAULT CHARSET=utf8 COMMENT='장비정보';

-- 테이블 데이터 ictsk_cudo.tb_device_info:~3 rows (대략적) 내보내기
DELETE FROM `tb_device_info`;
/*!40000 ALTER TABLE `tb_device_info` DISABLE KEYS */;
INSERT INTO `tb_device_info` (`DEVICE_ID`, `SITE_ID`, `DEVICE_TYPE_CD`, `DEVICE_IP`, `DEVICE_PORT`, `DEVICE_CON_ID`, `DEVICE_CON_PWD`, `DEVICE_CON_STATUS_CD`, `DEVICE_NAME`, `COMPANY_CD`, `MODEL_NAME`, `ENF_TYPE_CD`, `DEVICE_GUID`, `LED_WORD_ID`, `AUDIO_ID`, `SERVER_ID`, `BUSINESS_ID`, `INSTALL_DATETIME`, `REG_USER_ID`, `REG_DATE_TIME`, `MOD_USER_ID`, `MOD_DATE_TIME`, `LED_TYPE`, `RTSP_URL_MAIN`, `RTSP_URL_SUB`, `DEVICE_SIZE`, `AMOUNT`, `INTERVAL1`, `DIM_YN`, `DIM_CNT`, `FLASH_YN`, `FLASH_CNT`, `DEVICE_DISP_STATUS`, `HORIZONTAL`, `VERTICAL`, `TRAFFIC_LIGHT`) VALUES
	(312, 'D0001', '019', '192.168.219.154', 3344, 'admin', '********', '003', '테스트 카메라', '001', '라이브시큐', '006', NULL, NULL, NULL, 24, NULL, '2021-04-27 18:38:00', 'admin', '2021-04-27 18:38:03', NULL, '2021-06-03 18:21:05', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, '검지중', NULL, NULL, NULL),
	(313, 'D0001', '020', '192.168.219.15', 4574, 'admin', '********', '003', 'DFS #1 전광판', '001', '전광판', '003', NULL, NULL, NULL, 24, NULL, NULL, 'admin', '2021-04-27 18:39:48', NULL, '2021-06-03 18:21:05', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, '표출중', NULL, NULL, NULL),
	(314, 'D0001', '022', '192.168.219.15', 23, 'admin', '********', '003', 'DFS #1 레이터', '001', '라이브시큐레이더', '003', NULL, NULL, NULL, 24, NULL, NULL, 'admin', '2021-04-28 02:48:24', NULL, '2021-06-03 18:21:05', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, '---', NULL, NULL, NULL);
/*!40000 ALTER TABLE `tb_device_info` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_device_inout_type_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_device_inout_type_cd` (
  `DEVICE_INOUT_TYPE_CD` varchar(3) NOT NULL,
  `DEVICE_INOUT_TYPE_NAME` varchar(30) DEFAULT NULL,
  PRIMARY KEY (`DEVICE_INOUT_TYPE_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- 테이블 데이터 ictsk_cudo.tb_device_inout_type_cd:~3 rows (대략적) 내보내기
DELETE FROM `tb_device_inout_type_cd`;
/*!40000 ALTER TABLE `tb_device_inout_type_cd` DISABLE KEYS */;
INSERT INTO `tb_device_inout_type_cd` (`DEVICE_INOUT_TYPE_CD`, `DEVICE_INOUT_TYPE_NAME`) VALUES
	('001', '일반타입'),
	('002', '입력타입'),
	('003', '출력타입');
/*!40000 ALTER TABLE `tb_device_inout_type_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_device_type_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_device_type_cd` (
  `DEVICE_TYPE_CD` varchar(3) NOT NULL COMMENT '장비타입코드',
  `DEVICE_INOUT_TYPE_CD` varchar(3) NOT NULL COMMENT '장비입출력여부',
  `IS_DIGITAL` int(11) NOT NULL COMMENT '디지털인지 아날로그인지 구분(0:아날로그, 1디지털)',
  `DEVICE_TYPE_DESC` varchar(30) DEFAULT NULL COMMENT '설명',
  PRIMARY KEY (`DEVICE_TYPE_CD`),
  KEY `FK_DEVICE_INOUT_TYPE_CD` (`DEVICE_INOUT_TYPE_CD`),
  CONSTRAINT `FK_DEVICE_INOUT_TYPE_CD` FOREIGN KEY (`DEVICE_INOUT_TYPE_CD`) REFERENCES `tb_device_inout_type_cd` (`DEVICE_INOUT_TYPE_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='장비타입코드';

-- 테이블 데이터 ictsk_cudo.tb_device_type_cd:~24 rows (대략적) 내보내기
DELETE FROM `tb_device_type_cd`;
/*!40000 ALTER TABLE `tb_device_type_cd` DISABLE KEYS */;
INSERT INTO `tb_device_type_cd` (`DEVICE_TYPE_CD`, `DEVICE_INOUT_TYPE_CD`, `IS_DIGITAL`, `DEVICE_TYPE_DESC`) VALUES
	('001', '001', 1, '회전카메라'),
	('002', '002', 1, '고정카메라'),
	('003', '002', 1, 'IP비상벨'),
	('004', '002', 0, '아날로그비상벨'),
	('005', '001', 1, '장애관리제어기'),
	('006', '003', 1, '전광판'),
	('007', '001', 1, '보조카메라'),
	('008', '002', 1, '음성안내보조장치'),
	('009', '003', 1, '오디오아웃'),
	('010', '003', 1, '로고젝터'),
	('011', '003', 0, '바닥신호등'),
	('012', '003', 0, '활주로조명'),
	('013', '003', 1, '양방향보안등'),
	('014', '003', 1, '앰프'),
	('015', '001', 0, '폴대'),
	('016', '001', 0, '시트지'),
	('017', '003', 0, '집중조명'),
	('018', '003', 0, '도로표지명'),
	('019', '001', 0, 'DFS카메라'),
	('020', '003', 0, 'DFS전광판'),
	('021', '003', 0, '세로형전광판'),
	('022', '003', 0, '외부전광판'),
	('023', '002', 0, '횡단보도검지카메라'),
	('024', '002', 0, '횡단보도대기영역검지카메라');
/*!40000 ALTER TABLE `tb_device_type_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_dong_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_dong_cd` (
  `DONG_CD` varchar(3) NOT NULL COMMENT '동코드',
  `SIGUGUN_CD` varchar(5) NOT NULL COMMENT '시구군코드',
  `DONG_NAME` varchar(30) DEFAULT NULL COMMENT '동명',
  PRIMARY KEY (`DONG_CD`),
  KEY `FK_SIGUGUN_CD_DONG` (`SIGUGUN_CD`),
  CONSTRAINT `FK_SIGUGUN_CD_DONG` FOREIGN KEY (`SIGUGUN_CD`) REFERENCES `tb_sigugun_cd` (`SIGUGUN_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='동코드';

-- 테이블 데이터 ictsk_cudo.tb_dong_cd:~115 rows (대략적) 내보내기
DELETE FROM `tb_dong_cd`;
/*!40000 ALTER TABLE `tb_dong_cd` DISABLE KEYS */;
INSERT INTO `tb_dong_cd` (`DONG_CD`, `SIGUGUN_CD`, `DONG_NAME`) VALUES
	('001', '11200', '왕십리도선동'),
	('002', '11200', '가락동'),
	('003', '11200', '개포동'),
	('004', '11200', '거여동'),
	('005', '11200', '고덕동'),
	('006', '11200', '광장동'),
	('007', '11200', '구의1동'),
	('008', '11200', '구의2동'),
	('009', '11200', '구의동'),
	('010', '11200', '군자동'),
	('011', '11200', '금곡1가동'),
	('012', '11200', '금곡2가3동'),
	('013', '11200', '금호1가동'),
	('014', '11200', '금호2,3가동'),
	('015', '11200', '금호2.3가동'),
	('016', '11200', '금호2가3동'),
	('017', '11200', '금호4가동'),
	('018', '11200', '금호동'),
	('019', '11200', '금호동1가'),
	('020', '11200', '금호동2가'),
	('021', '11200', '금호동3가'),
	('022', '11200', '금호동4가'),
	('023', '11200', '길동'),
	('024', '11200', '내곡동'),
	('025', '11200', '논현동'),
	('026', '11200', '능동'),
	('027', '11200', '답십리동'),
	('028', '11200', '대치동'),
	('029', '11200', '도곡동'),
	('030', '11200', '도선동'),
	('031', '11200', '둔촌동'),
	('032', '11200', '마장동'),
	('033', '11200', '마천동'),
	('034', '11200', '면목동'),
	('035', '11200', '명일동'),
	('036', '11200', '모진동'),
	('037', '11200', '무학동'),
	('038', '11200', '문정동'),
	('039', '11200', '반포동'),
	('040', '11200', '방이동'),
	('041', '11200', '사근동'),
	('042', '11200', '삼성동'),
	('043', '11200', '삼전동'),
	('044', '11200', '상왕십리동'),
	('045', '11200', '상일동'),
	('046', '11200', '서초동'),
	('047', '11200', '석촌동'),
	('048', '11200', '성내동'),
	('049', '11200', '성동구'),
	('050', '11200', '성수1가1동'),
	('051', '11200', '성수1가2동'),
	('052', '11200', '성수1가동'),
	('053', '11200', '성수2가1동'),
	('054', '11200', '성수2가2동'),
	('055', '11200', '성수2가3동'),
	('056', '11200', '성수2가4동'),
	('057', '11200', '성수2가동'),
	('058', '11200', '성수동'),
	('059', '11200', '성수동1가'),
	('060', '11200', '성수동2가'),
	('061', '11200', '세곡동'),
	('062', '11200', '송정동'),
	('063', '11200', '송파동'),
	('064', '11200', '수서동'),
	('065', '11200', '시민신고웹'),
	('066', '11200', '신당동'),
	('067', '11200', '신사동'),
	('068', '11200', '신원동'),
	('069', '11200', '신천동'),
	('070', '11200', '암사동'),
	('071', '11200', '압구정동'),
	('072', '11200', '양재동'),
	('073', '11200', '역삼동'),
	('074', '11200', '염곡동'),
	('075', '11200', '오금동'),
	('076', '11200', '옥수1동'),
	('077', '11200', '옥수2동'),
	('078', '11200', '옥수동'),
	('079', '11200', '왕십리1동'),
	('080', '11200', '왕십리2동'),
	('081', '11200', '용답동'),
	('082', '11200', '용두동'),
	('083', '11200', '우면동'),
	('084', '11200', '원지동'),
	('085', '11200', '율현동'),
	('086', '11200', '응봉동'),
	('087', '11200', '이동'),
	('088', '11200', '일원동'),
	('089', '11200', '자곡동'),
	('090', '11200', '자양1동'),
	('091', '11200', '자양2동'),
	('092', '11200', '자양3동'),
	('093', '11200', '자양동'),
	('094', '11200', '잠실동'),
	('095', '11200', '잠원동'),
	('096', '11200', '장지동'),
	('097', '11200', '중곡1동'),
	('098', '11200', '중곡2동'),
	('099', '11200', '중곡3동'),
	('100', '11200', '중곡4동'),
	('101', '11200', '중곡동'),
	('102', '11200', '천호동'),
	('103', '11200', '청담동'),
	('104', '11200', '포이동'),
	('105', '11200', '풍납동'),
	('106', '11200', '하왕십리동'),
	('107', '11200', '하일동'),
	('108', '11200', '학동'),
	('109', '11200', '행당1동'),
	('110', '11200', '행당2동'),
	('111', '11200', '행당동'),
	('112', '11200', '홍익동'),
	('113', '11200', '화양동'),
	('114', '11200', '황학동'),
	('115', '11200', '흥인동');
/*!40000 ALTER TABLE `tb_dong_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_enf_type_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_enf_type_cd` (
  `ENF_TYPE_CD` varchar(3) NOT NULL COMMENT '단속타입코드',
  `ENF_TYPE_NAME` varchar(30) DEFAULT NULL COMMENT '코드명',
  PRIMARY KEY (`ENF_TYPE_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='단속타입코드';

-- 테이블 데이터 ictsk_cudo.tb_enf_type_cd:~6 rows (대략적) 내보내기
DELETE FROM `tb_enf_type_cd`;
/*!40000 ALTER TABLE `tb_enf_type_cd` DISABLE KEYS */;
INSERT INTO `tb_enf_type_cd` (`ENF_TYPE_CD`, `ENF_TYPE_NAME`) VALUES
	('001', '광역감시'),
	('002', '안전영역'),
	('003', '번호인식'),
	('004', '무단횡단'),
	('005', '유동인구'),
	('006', '구조물장비');
/*!40000 ALTER TABLE `tb_enf_type_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_led_word_info 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_led_word_info` (
  `LED_WORD_ID` int(11) NOT NULL AUTO_INCREMENT COMMENT '전광판문구아이디',
  `WORD` varchar(255) NOT NULL COMMENT '전광판문구',
  `COLOR_CD` varchar(3) DEFAULT NULL COMMENT '문구색상코드',
  `URL` varchar(255) DEFAULT NULL COMMENT '전송 이미지 URL경로',
  `WEBURL` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`LED_WORD_ID`),
  KEY `FK_COLOR_CD_LED_WORD` (`COLOR_CD`),
  CONSTRAINT `FK_COLOR_CD_LED_WORD` FOREIGN KEY (`COLOR_CD`) REFERENCES `tb_color_cd` (`COLOR_CD`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8 COMMENT='전광판문구정보';

-- 테이블 데이터 ictsk_cudo.tb_led_word_info:~9 rows (대략적) 내보내기
DELETE FROM `tb_led_word_info`;
/*!40000 ALTER TABLE `tb_led_word_info` DISABLE KEYS */;
INSERT INTO `tb_led_word_info` (`LED_WORD_ID`, `WORD`, `COLOR_CD`, `URL`, `WEBURL`) VALUES
	(1, '초록색 신호등', '003', 'http://192.168.10.68/image/default.jpg', NULL),
	(2, '빨강색 신호등', '004', 'http://192.168.10.68/image/default.jpg', NULL),
	(3, '성동구청 앞', '001', 'http://192.168.10.66:9094/Image/20191019102807553_CARNUM', NULL),
	(4, '성동구청 건너편', '001', 'http://192.168.10.66:9094/Image/20191019102803522_CARNUM', NULL),
	(5, '무학여고사거리 레노스블랑쉬', '001', 'http://192.168.10.66:9094/Image/20191019102728852_CARNUM', NULL),
	(6, '무학여고사거리 신한은행', '001', 'http://192.168.10.66:9094/Image/20191019102442603_CARNUM', NULL),
	(7, '우회전 기본문구', '001', 'http://192.168.10.68/image/coulmn_red.jpg', NULL),
	(8, '우회전 녹색신호1', '001', 'http://192.168.10.68/image/coulmn_green1.jpg', NULL),
	(9, '우회전 녹색신호2', '001', 'http://192.168.10.68/image/coulmn_green2.jpg', NULL);
/*!40000 ALTER TABLE `tb_led_word_info` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_people_cnt_info 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_people_cnt_info` (
  `SITE_ID` varchar(10) NOT NULL,
  `DATE_TIME` datetime NOT NULL,
  `COMPANY_CD` varchar(3) NOT NULL,
  `SIGNAL_COLOR` int(11) NOT NULL,
  `FORWARD_COUNT` int(11) NOT NULL,
  `BACKWARD_COUNT` int(11) NOT NULL,
  KEY `PEOPLE_CNT_DATE_TIME` (`DATE_TIME`) USING BTREE,
  KEY `PEOPLE_CNT_SITE_ID` (`SITE_ID`) USING BTREE,
  KEY `COMPANY_CD` (`COMPANY_CD`) USING BTREE,
  KEY `FORWARD_COUNT` (`FORWARD_COUNT`) USING BTREE,
  KEY `BACKWARD_COUNT` (`BACKWARD_COUNT`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='쿠도, 패스넷장비 피플카운팅 데이터';

-- 테이블 데이터 ictsk_cudo.tb_people_cnt_info:~8 rows (대략적) 내보내기
DELETE FROM `tb_people_cnt_info`;
/*!40000 ALTER TABLE `tb_people_cnt_info` DISABLE KEYS */;
INSERT INTO `tb_people_cnt_info` (`SITE_ID`, `DATE_TIME`, `COMPANY_CD`, `SIGNAL_COLOR`, `FORWARD_COUNT`, `BACKWARD_COUNT`) VALUES
	('S0003', '2021-01-07 11:21:36', '005', 0, 5, 0),
	('S0003', '2021-01-07 11:50:34', '005', 0, 12, 0),
	('S0003', '2021-01-07 12:24:54', '005', 0, 11, 0),
	('S0003', '2021-01-07 13:19:00', '005', 0, 2, 0),
	('S0003', '2021-01-07 11:21:36', '005', 0, 5, 0),
	('S0003', '2021-01-07 11:50:34', '005', 0, 12, 0),
	('S0003', '2021-01-07 12:24:54', '005', 0, 11, 0),
	('S0003', '2021-01-07 13:19:00', '005', 0, 2, 0);
/*!40000 ALTER TABLE `tb_people_cnt_info` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_people_cnt_info_hourly 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_people_cnt_info_hourly` (
  `SITE_ID` varchar(10) NOT NULL,
  `DATE_TIME` datetime NOT NULL,
  `COMPANY_CD` varchar(3) NOT NULL,
  `FORWARD_CNT` int(11) NOT NULL,
  `BACKWARD_CNT` int(11) NOT NULL,
  PRIMARY KEY (`SITE_ID`,`DATE_TIME`),
  KEY `SITE_ID` (`SITE_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='시간별 쿠도 피플카운팅 데이터';

-- 테이블 데이터 ictsk_cudo.tb_people_cnt_info_hourly:~0 rows (대략적) 내보내기
DELETE FROM `tb_people_cnt_info_hourly`;
/*!40000 ALTER TABLE `tb_people_cnt_info_hourly` DISABLE KEYS */;
/*!40000 ALTER TABLE `tb_people_cnt_info_hourly` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_server_info 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_server_info` (
  `SERVER_ID` int(11) NOT NULL AUTO_INCREMENT COMMENT '서버아이디',
  `SERVER_TYPE_CD` varchar(3) NOT NULL COMMENT '서버타입코드',
  `SERVER_IP` varchar(15) DEFAULT NULL COMMENT '서버아이디',
  `SERVER_PORT` int(11) DEFAULT NULL COMMENT '서버포트',
  `SERVER_CON_ID` varchar(30) DEFAULT NULL COMMENT '연결아이디',
  `SERVER_CON_PWD` varchar(30) DEFAULT NULL COMMENT '연결패스워드',
  `SERVER_NAME` varchar(100) DEFAULT NULL COMMENT '서버명',
  `COMPANY_CD` varchar(3) DEFAULT NULL COMMENT '회사코드',
  `REG_USER_ID` varchar(30) NOT NULL COMMENT '등록자아이디',
  `REG_DATE_TIME` datetime NOT NULL DEFAULT current_timestamp() COMMENT '등록시간',
  `MOD_USER_ID` varchar(30) DEFAULT NULL COMMENT '수정아이디',
  `MOD_DATE_TIME` datetime DEFAULT NULL COMMENT '수정시간',
  PRIMARY KEY (`SERVER_ID`),
  KEY `FK_SERVER_TYPE_CD_SERVER` (`SERVER_TYPE_CD`),
  KEY `FK_COMPANY_CD_SERVER` (`COMPANY_CD`),
  KEY `FK_REG_USER_ID_SERVER` (`REG_USER_ID`),
  KEY `FK_MOD_USER_ID_SERVER` (`MOD_USER_ID`),
  CONSTRAINT `FK_COMPANY_CD_SERVER` FOREIGN KEY (`COMPANY_CD`) REFERENCES `tb_company_cd` (`COMPANY_CD`),
  CONSTRAINT `FK_SERVER_TYPE_CD_SERVER` FOREIGN KEY (`SERVER_TYPE_CD`) REFERENCES `tb_server_type_cd` (`SERVER_TYPE_CD`)
) ENGINE=InnoDB AUTO_INCREMENT=25 DEFAULT CHARSET=utf8 COMMENT='서버정보';

-- 테이블 데이터 ictsk_cudo.tb_server_info:~0 rows (대략적) 내보내기
DELETE FROM `tb_server_info`;
/*!40000 ALTER TABLE `tb_server_info` DISABLE KEYS */;
INSERT INTO `tb_server_info` (`SERVER_ID`, `SERVER_TYPE_CD`, `SERVER_IP`, `SERVER_PORT`, `SERVER_CON_ID`, `SERVER_CON_PWD`, `SERVER_NAME`, `COMPANY_CD`, `REG_USER_ID`, `REG_DATE_TIME`, `MOD_USER_ID`, `MOD_DATE_TIME`) VALUES
	(24, '018', '192.168.219.15', 9874, 'CUPC', '', 'DFS Server', '001', 'admin', '2021-04-27 18:30:44', 'admin', '2021-04-27 18:30:52');
/*!40000 ALTER TABLE `tb_server_info` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_server_type_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_server_type_cd` (
  `SERVER_TYPE_CD` varchar(3) NOT NULL COMMENT '서버타입코드',
  `SERVER_TYPE_DESC` varchar(30) DEFAULT NULL COMMENT '코드명',
  PRIMARY KEY (`SERVER_TYPE_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='서버타입코드';

-- 테이블 데이터 ictsk_cudo.tb_server_type_cd:~18 rows (대략적) 내보내기
DELETE FROM `tb_server_type_cd`;
/*!40000 ALTER TABLE `tb_server_type_cd` DISABLE KEYS */;
INSERT INTO `tb_server_type_cd` (`SERVER_TYPE_CD`, `SERVER_TYPE_DESC`) VALUES
	('001', '지능형연계모듈'),
	('002', '번호인식서버'),
	('003', 'DB서버'),
	('004', 'WEB서버'),
	('005', '전광판서버'),
	('006', '영상중계서버'),
	('007', '장애관리제어서버'),
	('008', '카메라연계서버'),
	('009', '정지선위반단속서버'),
	('010', '통합연계서버'),
	('011', '뉴코리아 비상벨연계모듈'),
	('012', '쿠도지능형서버'),
	('013', '이미지서버'),
	('014', '패스넷연동서버'),
	('015', '뉴코리아 비상벨서버'),
	('016', 'AI연계모듈'),
	('017', 'AI서버'),
	('018', 'DFS서버');
/*!40000 ALTER TABLE `tb_server_type_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_sigugun_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_sigugun_cd` (
  `SIGUGUN_CD` varchar(5) NOT NULL COMMENT '시구군코드',
  `SIGUGUN_DESC` varchar(30) DEFAULT NULL COMMENT '코드명',
  PRIMARY KEY (`SIGUGUN_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='시구군코드';

-- 테이블 데이터 ictsk_cudo.tb_sigugun_cd:~0 rows (대략적) 내보내기
DELETE FROM `tb_sigugun_cd`;
/*!40000 ALTER TABLE `tb_sigugun_cd` DISABLE KEYS */;
INSERT INTO `tb_sigugun_cd` (`SIGUGUN_CD`, `SIGUGUN_DESC`) VALUES
	('11200', '성동구');
/*!40000 ALTER TABLE `tb_sigugun_cd` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_site_group_info 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_site_group_info` (
  `SITE_GROUP_CD` varchar(3) NOT NULL,
  `SITE_GROUP_NAME` varchar(255) NOT NULL,
  PRIMARY KEY (`SITE_GROUP_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- 테이블 데이터 ictsk_cudo.tb_site_group_info:~44 rows (대략적) 내보내기
DELETE FROM `tb_site_group_info`;
/*!40000 ALTER TABLE `tb_site_group_info` DISABLE KEYS */;
INSERT INTO `tb_site_group_info` (`SITE_GROUP_CD`, `SITE_GROUP_NAME`) VALUES
	('001', '성동구청 앞'),
	('002', '무학여고사거리(고)'),
	('003', '무학여고사거리(행)'),
	('004', '왕십리역4번출구'),
	('005', '소월아트홀 앞'),
	('006', '옥정초 정문'),
	('007', '행당 과선교'),
	('008', '한양시장 주변'),
	('009', '마장주민센터교차로(마)'),
	('010', '마장주민센터교차로(동)'),
	('011', '사근삼거리'),
	('012', '응봉파출소'),
	('013', '금호초 후문'),
	('014', 'E편한세상 후문'),
	('015', '성수1가제2동주민센터'),
	('016', '서울숲역 3번 출구 공원입구 앞'),
	('017', '경일초교'),
	('101', '유동인구'),
	('18', '옥수파크힐스정문'),
	('19', '독서당인문아카데미'),
	('20', '행현초 정문주변'),
	('201', 'DFS그룹'),
	('21', '영광교회 주변'),
	('22', '경동초정문'),
	('23', '보건소주변'),
	('24', '도선동 주민센터 앞'),
	('25', '텐즈힐1단지 상가 앞'),
	('26', '한양여대 주변'),
	('27', '참빛부동산앞'),
	('28', '옥수리버젠 부출입구'),
	('29', '옥수역 동측(2번출구)'),
	('30', '옥정중주변'),
	('31', '뚝섬역4번출구'),
	('32', '송정동 왕약국'),
	('33', '숭신초등학교 건너편'),
	('34', '성수 현대자동차 주변'),
	('35', '우리은행앞'),
	('36', '성동구청 건너편'),
	('37', '왕십리역4번출구 건너편'),
	('38', '성수1가제2동주민센터 건너편 이디야 앞'),
	('39', '서울숲역 2번 출구 CU편의점 앞'),
	('40', '성수우동 앞'),
	('41', '옥수역 서측(하나은행)'),
	('999', '신규지점');
/*!40000 ALTER TABLE `tb_site_group_info` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_site_info 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_site_info` (
  `SITE_ID` varchar(10) NOT NULL COMMENT '사이트아이디',
  `SITE_GROUP_CD` varchar(3) DEFAULT NULL,
  `SITE_NAME` varchar(200) NOT NULL COMMENT '사이트명',
  `SITE_ADDR_OLD` varchar(200) DEFAULT NULL COMMENT '구주소',
  `SITE_ADDR_NEW` varchar(200) DEFAULT NULL COMMENT '신주소',
  `LAT` varchar(20) DEFAULT NULL COMMENT '위도',
  `LON` varchar(20) DEFAULT NULL COMMENT '경도',
  `SIGUGUN_CD` varchar(5) DEFAULT NULL COMMENT '시구군코드',
  `DONG_CD` varchar(3) DEFAULT NULL COMMENT '동코드',
  `REG_USER_ID` varchar(30) NOT NULL COMMENT '등록자아이디',
  `REG_DATE_TIME` datetime NOT NULL DEFAULT current_timestamp() COMMENT '등록일자',
  `MOD_USER_ID` varchar(30) DEFAULT NULL COMMENT '수정아이디',
  `MOD_DATE_TIME` datetime DEFAULT NULL COMMENT '수정시간',
  `SITE_DESC` varchar(100) DEFAULT NULL COMMENT '설명',
  `LINE_COUNT` int(10) unsigned DEFAULT NULL COMMENT '차선수',
  `YYYY` varchar(12) DEFAULT NULL,
  `OP_DATE` varchar(12) DEFAULT NULL,
  `SITE_TYPE_CD` varchar(2) DEFAULT NULL,
  `SERVER_ID` int(11) DEFAULT NULL,
  `CONTROL_NUM` varchar(15) DEFAULT NULL,
  PRIMARY KEY (`SITE_ID`),
  KEY `FK_SIGUGUN_CD_SITE` (`SIGUGUN_CD`),
  KEY `FK_REG_USER_ID_SITE` (`REG_USER_ID`),
  KEY `FK_MOD_USER_ID_SITE` (`MOD_USER_ID`),
  KEY `FK_DONG_CD_SITE` (`DONG_CD`),
  KEY `FK_SITE_GROUP_CD` (`SITE_GROUP_CD`),
  CONSTRAINT `FK_DONG_CD_SITE` FOREIGN KEY (`DONG_CD`) REFERENCES `tb_dong_cd` (`DONG_CD`),
  CONSTRAINT `FK_SIGUGUN_CD_SITE` FOREIGN KEY (`SIGUGUN_CD`) REFERENCES `tb_sigugun_cd` (`SIGUGUN_CD`),
  CONSTRAINT `FK_SITE_GROUP_CD` FOREIGN KEY (`SITE_GROUP_CD`) REFERENCES `tb_site_group_info` (`SITE_GROUP_CD`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='사이트정보';

-- 테이블 데이터 ictsk_cudo.tb_site_info:~0 rows (대략적) 내보내기
DELETE FROM `tb_site_info`;
/*!40000 ALTER TABLE `tb_site_info` DISABLE KEYS */;
INSERT INTO `tb_site_info` (`SITE_ID`, `SITE_GROUP_CD`, `SITE_NAME`, `SITE_ADDR_OLD`, `SITE_ADDR_NEW`, `LAT`, `LON`, `SIGUGUN_CD`, `DONG_CD`, `REG_USER_ID`, `REG_DATE_TIME`, `MOD_USER_ID`, `MOD_DATE_TIME`, `SITE_DESC`, `LINE_COUNT`, `YYYY`, `OP_DATE`, `SITE_TYPE_CD`, `SERVER_ID`, `CONTROL_NUM`) VALUES
	('D0001', '201', 'DFS #1', NULL, NULL, NULL, NULL, NULL, NULL, 'admin', '2021-04-27 18:32:07', 'admin', '2021-04-27 18:32:12', NULL, NULL, NULL, NULL, NULL, 24, NULL);
/*!40000 ALTER TABLE `tb_site_info` ENABLE KEYS */;

-- 테이블 ictsk_cudo.tb_site_type_cd 구조 내보내기
CREATE TABLE IF NOT EXISTS `tb_site_type_cd` (
  `SITE_TYPE_CD` varchar(2) NOT NULL,
  `SITE_TYPE_NAME` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- 테이블 데이터 ictsk_cudo.tb_site_type_cd:~5 rows (대략적) 내보내기
DELETE FROM `tb_site_type_cd`;
/*!40000 ALTER TABLE `tb_site_type_cd` DISABLE KEYS */;
INSERT INTO `tb_site_type_cd` (`SITE_TYPE_CD`, `SITE_TYPE_NAME`) VALUES
	('01', '스마트횡단보도'),
	('02', '과속경보시스템'),
	('03', '스마트쉼터'),
	('04', '기타'),
	('05', '우회전감음');
/*!40000 ALTER TABLE `tb_site_type_cd` ENABLE KEYS */;

/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
