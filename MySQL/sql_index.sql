-- Dynamic SQL (동적 SQL)

-- 동적 SQL을 활용한 데이터 조회
PREPARE dynamic_query
From 'SELECT * FROM customer WHERE customer_id = ?';
-- 실행할 SQL문 준비(동적 쿼리 정의)

SET @a = 1;
-- ?에 넣을 값 변수에 저장

EXECUTE dynamic_query USING @a;
-- 변수 값을 ?에 넣고 실행 (동적 쿼리 호출)

DEALLOCATE PREPARE dynamic_query;
-- 준비된 SQL문(동적 쿼리)을 제거

-- 동적 SQL을 실행하기 위한 스토어드 프로시저 생성
DROP PROCEDURE IF EXISTS doit_dynamic;

DELIMITER ;;
CREATE PROCEDURE doit_dynamic (t_name VARCHAR(50), c_name VARCHAR(50), customer_id INT)
BEGIN
		SET @t_name = t_name;
        SET @c_name = c_name;
        SET @customer_id = customer_id;
        SET @sql = CONCAT('SELECT ', @c_name,
						  ' FROM ', @t_name,
                          ' WHERE customer_id = ', @customer_id);
                          
		SELECT @sql;
        
        PREPARE dynamic_query FROM @sql;
        
        EXECUTE dynamic_query;
        
        DEALLOCATE PREPARE dynamic_query;
END ;;
DELIMITER ;

CALL doit_dynamic('payment', '*', 1);

-- ----------------------------------------------------------------------------------------------------
-- 클러스터형 인덱스
USE doitsql;

DROP TABLE IF EXISTS doit_clusterindex;

CREATE TABLE doit_clusterindex (col_1 INT,
								col_2 VARCHAR(50),
								col_3 VARCHAR(50)
							    );
                                
INSERT INTO doit_clusterindex VALUES (2, '사자', 'lion');
INSERT INTO doit_clusterindex VALUES (5, '호랑이', 'tiger');
INSERT INTO doit_clusterindex VALUES (3, '얼룩말', 'zbera');
INSERT INTO doit_clusterindex VALUES (4, '코뿔소', 'Rhinoceros');
INSERT INTO doit_clusterindex VALUES (1, '거북이', 'turtle');

SELECT * FROM doit_clusterindex;

-- 비클러스터형 인덱스
USE doitsql;

DROP TABLE IF EXISTS doit_nonclusterindex;

CREATE TABLE doit_nonclusterindex (col_1 INT,
								col_2 VARCHAR(50),
								col_3 VARCHAR(50)
							    );
                                
INSERT INTO doit_nonclusterindex VALUES (2, '사자', 'lion');
INSERT INTO doit_nonclusterindex VALUES (5, '호랑이', 'tiger');
INSERT INTO doit_nonclusterindex VALUES (3, '얼룩말', 'zbera');
INSERT INTO doit_nonclusterindex VALUES (4, '코뿔소', 'Rhinoceros');
INSERT INTO doit_nonclusterindex VALUES (1, '거북이', 'turtle');

SELECT * FROM doit_nonclusterindex;

-- 비클러스터형 인덱스 생성
CREATE INDEX ix_doit_nonclusterindex_1 ON doit_nonclusterindex(col_1);

SELECT * FROM doit_nonclusterindex;

-- 새로운 데이터 입력
INSERT INTO doit_nonclusterindex VALUES (0, '물고기', 'fish');
SELECT * FROM doit_nonclusterindex;

-- 각 역별로 인덱스 생성
CREATE INDEX ix_doit_nonclusterindex_2 ON doit_nonclusterindex(col_2);
CREATE INDEX ix_doit_nonclusterindex_3 ON doit_nonclusterindex(col_3);
SELECT * FROM doit_nonclusterindex;
-- 비클러스터형 인덱스는 여러개를 만들 수 있다. 각 열을 모두 인덱스로 만든 코드(데이터 정렬 순서는 변함 없음)

-- 복합키 인덱스 생성
CREATE INDEX ix_doit_nonclusterindex_1_2 ON doit_nonclusterindex(col_1, col_2);
CREATE INDEX ix_doit_nonclusterindex_1_3 ON doit_nonclusterindex(col_1, col_3);
-- 열을 2개 이상 묶어서 인덱스 생성 비클러스트형은 인덱스 순서에 따라 인덱스 페이지 내부에 저열하므로 열의 순서가 중요하다

SHOW INDEX FROM doit_nonclusterindex;
-- 테이블에 생성되어 있는 모든 인덱스 이름과 정의 정보 / 순서를 알 수 있다.

-- 인덱스 삭제
DROP INDEX ix_doit_nonclusterindex_1_2 ON doit_nonclusterindex;
DROP INDEX ix_doit_nonclusterindex_1_3 ON doit_nonclusterindex;
SHOW INDEX FROM doit_nonclusterindex;