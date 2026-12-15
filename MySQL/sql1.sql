/*CREATE TABLE doit_create_table (
col_1 INT,					-- 정수형 자료형
col_2 VARCHAR(50),			-- 문자열 50개 자료형
col_3 DATETIME				-- 날짜 자료형
);

DROP TABLE doit_create_table;	-- 테이블 삭제 */

CREATE TABLE doit_dml (
col_1 INT,					
col_2 VARCHAR(50),			
col_3 DATETIME				
);
INSERT INTO doit_dml(col_1, col_2, col_3)
VALUES(1, 'doitsql', '2023-01-01'),
(2, 'dothatsql', '2026-08-03');

DELETE FROM doit_dml		-- col_1이 1인 데이터 하나만 삭제(limit)
WHERE col_1 = 1 
LIMIT 1;

DELETE FROM doit_dml
WHERE col_2 = 'dothatsql'
LIMIT 1;

-- 테이블 조회하여 삽입한 데이터 확인
SELECT * FROM doit_dml;

INSERT INTO doit_dml		-- 열 이름 생략하고 데이터 추가
VALUES (2, '열 이름 생략', '2023-01-02');

-- 특정 열에만 데이터 삽입
INSERT INTO doit_dml(col_1, col_2) VALUES(3, 'col_3 값 생략');

-- 삽입할 데이터의 순서 변경
INSERT INTO doit_dml(col_1, col_3, col_2) VALUES(4, '2023-01-03', '열 순서 변경');

-- 여러 데이터 한 번에 삽입
INSERT INTO doit_dml(col_1, col_2, col_3)
VALUES (5, '데이터 입력5', '2023-01-03'), (6, '데이터 입력6', '2023-01-04'), (7, '데이터 입력7', '2023-01-03');
SELECT * FROM doit_dml;

-- NULL을 허용하지 않는 테이블 생성 후 NULL 삽입 시 오류가 발생한 예
CREATE TABLE doit_notnull(
col_1 INT,
col_2 VARCHAR(50) NOT NULL
);
-- 오류 발생 col_2의 값이 NULL이므로
INSERT INTO doit_notnull(col_1) VALUES(1);
SELECT * FROM doit_notnull;

-- 현재 세션에서만 안전모드 비활성화, 세션이나 연결 끊고 다시 연결하면 명령어 다시 실행해야됨
SET SQL_SAFE_UPDATES = 0;

-- UPDATE문으로 데이터 수정 1 (안전모드 비할성화 하지 않고 실행하면 오류 발생)
UPDATE doit_dml SET col_2 = '데이터 수정'
WHERE col_1 = 4;
SELECT * FROM doit_dml;

-- UPDATE 문으로 "테이블 전체 수정"
UPDATE doit_dml SET col_1 = col_1 + 10;
SELECT * FROM doit_dml;

-- DELETE 문으로 데이터 수정
DELETE FROM doit_DML WHERE col_1 = 14;
SELECT * FROM doIT_DML;

-- DELETE 문으로 테이블 전체 데이터 삭제, "테이블은 남아있고 안에 데이터만 삭제된다"
DELETE FROM doit_dml;
SELECT * FROM doit_dml;
ROLLBACK;

-- 첫 번째 열에 AUTO_INCREMENT 적용, AUTO_INCREMENT = 새로운 행이 추가될때 1씩 증가
USE doitsql;
CREATE TABLE doit_increment(
col_1 INT AUTO_INCREMENT PRIMARY KEY,
col_2 VARCHAR(50),
col_3 INT
);
INSERT INTO doit_INCREMeNT(COl_2, col_3) VALUES('1 자동입력', 1);
INSERT INTO DOIT_INCRement(cOL_2, COL_3) VALUES('2 자동입력', 2);

SELECT * FROM doiT_incrEment;

-- 자동으로 입력되는 값을 100부터 시작
ALTER TABLE DOIT_increment AUTO_INCREMENT=100;

INSERT INTO doit_incrEmENt(cOL_2, cOl_3)
VALUES('시작값이 변경되었을까?', 0);

SELECT * FROM doit_increment;

-- 자동으로 입력되는 값이 5씩 증가
SET @@auto_increment_increment = 5;

INSERT INTO doit_increment(Col_2, col_3) VALUES('5씩 증가할까? (1)', 0);
INSERT INTO doiT_Increment(CoL_2, Col_3) VALUES('5씩 증가할까? (2)', 0);

SELECT * FROM doit_increment;

-- 자동 커밋을 해제
SET autocommit = 0;

/* 여기부터
-- 트랜잭션을 시작
START TRANSACTION;

-- 데이터 수정
UPDATE doit_increment
SET col_3 = 55
WHERE col_2 = '5씩 증가할까? (1)';

-- 변경 내용을 최종 확정
COMMIT;
여기까지 하나의 트랜잭션 */

START TRANSACTION;

-- 정보 삭제
DELETE FROM doit_increment
WHERE col_2 = '5씩 증가할까? (2)';

-- 삭제 내용을 확인
SELECT * FROM doit_increment;

-- 삭제 작업을 취소
ROLLBACK;

-- 삭제한 정보가 복구 됐는지 확인
SELECT * FROM doit_increment;
