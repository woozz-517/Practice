-- 스토어드 프로시저

DELIMITER //
CREATE PROCEDURE doit_proc()
BEGIN
		DECLARE customer_cnt INT;
        DECLARE add_number INT;
        
        SET customer_cnt = 0;
        SET add_number = 100;
        SET customer_cnt = (SELECT COUNT(*) FROM customer);
        
        SELECT customer_cnt + add_number;
END //
DELIMITER ;

-- 스토어드 프로시저 호출
CALL doit_proc();

-- 스토어드 프로시저 내용 확인
SHOW CREATE PROCEDURE doit_proc;

DROP PROCEDURE doit_proc;

-- ----------------------------------------------------------------------------------------------
-- IF문을 활용한 데이터 조회
SELECT store_id, IF(store_id=1, '일', '이') AS one_two
FROM customer
GROUP BY store_id;

-- IF문을 실행하기 위한 스토어드 프로시저 생성
DROP PROCEDURE IF EXISTS doit_if;

DELIMITER //
CREATE PROCEDURE doit_if(customer_id_input INT)
BEGIN
		DECLARE store_id_i INT;
        DECLARE s_id_one INT;
        DECLARE s_id_two INT;
        
        SET store_id_i = (SELECT store_id
						  FROM customer
                          WHERE customer_id = customer_id_input);
                          
		IF store_id_i = 1 THEN SET s_id_one = 1;
						  ELSE SET s_id_two = 2;
		END IF;
        
        SELECT store_id_i, s_id_one, s_id_two;
END //
DELIMITER ;

CALL doit_if(4);
        
-- ------------------------------------------------------------------------------------------
-- CASE 문을 활용한 데이터 조회
SELECT  customer_id, SUM(amount) AS amount,
		CASE WHEN SUM(amount) >= 150 THEN 'VVIP'
			 WHEN SUM(amount) >= 120 THEN 'VIP'
			 WHEN SUM(amount) >= 100 THEN 'GOLD'
			 WHEN SUM(amount) >= 80 THEN 'SILVER'
			 ELSE 'BRONZE'
        END AS customer_level
FROM payment
GROUP BY customer_id
ORDER BY amount DESC;

-- CASE 문을 실행하기 위한 스토어드 프로시저 생성
DROP PROCEDURE IF EXISTS doit_case;
-- doit_case 프로시저가 존재한다면 삭제해라

DELIMITER //
CREATE PROCEDURE doit_case(customer_id_input INT)
BEGIN
		DECLARE customer_level VARCHAR(10);
        DECLARE amount_sum float;
        
        SET amount_sum = (SELECT SUM(amount)
						  FROM payment
                          WHERE customer_id = customer_id_input
                          GROUP BY customer_id);
		CASE WHEN amount_sum >= 150 THEN SET customer_level = 'VVIP';
			 WHEN amount_sum >= 120 THEN SET customer_level = 'VIP';
             WHEN amount_sum >= 100 THEN SET customer_level = 'GOLD';
             WHEN amount_sum >= 80 THEN SET customer_level = 'SILVER';
             ELSE SET customer_level = 'BRONZE';
		END CASE;
        SELECT customer_id_input AS customer_id, amount_sum, customer_level;
END //
DELIMITER ;

CALL doit_case(99);

-- --------------------------------------------------------------------------------------
-- WHILE ~ LEAVE 문을 실행하기 위한 스토어드 프로시저 생성
DROP PROCEDURE IF EXISTS doit_while;

DELIMITER //
CREATE PROCEDURE doit_while (param_1 INT, param_2 INT)
BEGIN
		DECLARE i INT;
        DECLARE while_sum INT;
        
        SET i = 1;
        SET while_sum = 0;
        
        myWhile:
					WHILE(i <= param_1) DO
								SET while_sum = while_sum + param_2;
                                SET i = i + 1;
                                
                                IF (while_sum > 100) THEN LEAVE myWhile;
                                END IF;
					END WHILE;
		SELECT while_sum;
END //
DELIMITER ;

CALL doit_while(1000, 3);
