-- STORED FUNCTION (함수) -> 반환형이 있다(RETURN)

-- 함수 생성 권한 부여
SET GLOBAL log_bin_trust_function_creators = 1;
-- 0은 권한 삭제, 1은 권한 부여

-- 스토어드 함수 생성
USE doitsql;

DROP FUNCTION IF EXISTS user_sum;

DELIMITER ;;
CREATE FUNCTION user_sum(num_1 INT, num_2 INT)
RETURNS INT
BEGIN
		RETURN num_1 + num_2;
END ;;
DELIMITER ;

-- 스토어드 함수 호출
SELECT user_sum(1,5);

-- 스토어드 함수 내용 확인
SHOW CREATE FUNCTION user_sum;

-- 스토어드 함수 삭제
DROP FUNCTION user_sum;