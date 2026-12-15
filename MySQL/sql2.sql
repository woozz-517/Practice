-- 교재 2
-- ---------------------------------------------------------------------------
-- JOIN

USE sakila;

-- 내부 조인한 테이블에서 조건에 맞는 데이터 조회
SELECT
	a.customer_id, a.store_id, a.first_name, a.last_name, a.email,
	a.address_id AS a_address_id,
	b.address_id AS b_address_id, 
	b.address, b.district, b.city_id, 
	b.postal_code, b.phone, b.location
FROM customer AS a
	INNER JOIN address AS b ON a.address_id = b.address_id;
-- WHERE a.first_name = 'ROSA';

-- LEFT OUTER JOIN 결과 조회
SELECT a.address, a.address_id AS a_address_id,
	   b.address_id As b_address_id, b.store_id
FROM address AS a
LEFT OUTER JOIN store AS b ON a.address_id = b.address_id;
-- a의 데이터, a.address_id = b.address_id인 데이터 총 2가지가 조회된다

-- RIGHT OUTER JOIN한 결과 조회
SELECT a.address, a.address_id AS a_address_id,
	   b.address_id AS b_addressid, b.store_id
FROM address AS a
RIGHT OUTER JOIN store AS b ON a.address_id = b.address_id;
-- b의 데이터, a.address_id = b.address_id인 데이터 총 2가지가 조회된다

-- FULL OUTER JOIN한 결과 조회
SELECT a.address_id AS a_address_id, a.store_id,
	   b.address, b.address_id AS b_address_id
FROM store AS a
LEFT OUTER JOIN address AS b ON a.address_id = b.address_id

UNION

SELECT a.address_id AS a_address_id, a.store_id,
	   b.address, b.address_id AS b_addressid
FROM store AS a
RIGHT OUTER JOIN address AS b ON a.address_id = b.address_id;
-- 중복된 결과를 제외하고 두 데이터의 결과가 조회된다
-- UNION을 사용할 때 공통 컬럼의 위치를 맞줘줘야 행이 제대로 출력된다

/* 1. world DB에서 country, city 테이블이 있습니다. country 테이블의 Name 열에서 'United States'인 데이터와
	  city 테이블에서 해당 국가와 일치하는 데이터를 조회하는 쿼리를 작성하세요. 이때 INNER JOIN을 활용한 쿼리를 작성해보세요 */

USE world;

SELECT *
FROM country AS con
INNER JOIN city AS cit
ON con.Code = cit.CountryCode
WHERE con.Name = 'United States';

/* 2. World DB에서 city 테이블에서 인구가 가장 많은 상위 도시 10개를 구하고,
	  country 테이블에서 해당 도시의 국가 이름과 총 인구, GNP, 수명 정보를 조회하는 쿼리를 작성하세요.
      이 때 JOIN을 활요한 쿼리를 작성해보세요. */
      
USE world;

SELECT cit.Name AS city_Name, cit.Population AS city_Population,
con.Name AS country_Name, con.Population AS con_Population, con.GNP, con.LifeExpectancy
FROM country AS con
INNER JOIN city AS cit
ON con.Code = cit.CountryCode
ORDER BY cit.Population DESC
LIMIT 10;




-- ---------------------------------------------------------------------------
-- ORDER BY 정렬

-- first_name 열을 기준으로 정렬(ASC 생략 기본값 ASC)
SELECT * FROM customer ORDER BY first_name;

-- first_name 열을 오름차순으로 정렬
SELECT * FROM customer ORDER BY first_name ASC;

-- first_name 열을 내림차순으로 정렬
SELECT * FROM customer ORDER BY first_name DESC;

-- LIMIT으로 상위 10개의 데이터 조회
SELECT * FROM customer ORDER BY store_id DESC, first_name ASC LIMIT 10;

-- 첫 번째 글자가 A로 시작하는 데이터 조회
SELECT * FROM customer WHERE first_name LIKE 'A%';

-- 데이터 100개를 건너뛰고 데이터 10개 조회
SELECT * FROM customer ORDER BY customer_id ASC LIMIT 10 OFFSET 100;

-- ---------------------------------------------------------------------------
USE sakila;

-- address_id 가 200 미만인 행을 조회
SELECT * FROM customer WHERE address_id < 200;

-- payment_dat 가 2005년 7월 9일 미만인 행을 조회
SELECT * FROM payment WHERE payment_date < '2005-07-09';

-- first_name 열에서 M ~ O 범위의 데이터 조회
SELECT * FROM customer WHERE first_name BETWEEN 'M' AND 'O';

-- first_name 열에서 M ~ O 범위의 값을 제외한 데이터 조회
SELECT * FROM customer WHERE first_name NOT BETWEEN 'M' AND 'O';

-- 두 조건을 만족하는 데이터 조회
SELECT * FROM city WHERE city = 'Sunnyvale' AND country_id = 103;

-- OR를 두 개 이상 사용한 경우
SELECT * FROM customer WHERE first_name = 'MARIA' OR first_name = 'LINDA' OR 
							 first_name = 'NANCY';
                             
-- IN을 활용한 데이터 조회
SELECT * FROM customer WHERE first_name IN ('MARIA', 'LINDA', 'NANCY');

-- ------------------------------------------------------------------------
-- 와일드 카드

-- 첫 번째 글자가 A로 시작하는 데이터 조회
SELECT * FROM customer WHERE first_name LIKE 'A%';

-- 첫 번째 글자가 AA로 시작하는 데이터 조회
SELECT * FROM customer WHERE first_name LIKE 'AA%';

-- A로 시작하면서 문자열 길이가 3인 데이터 조회
SELECT * FROM customer WHERE first_name LIKE 'A__';

-- A_R로 시작하는 문자열 조회
SELECT * FROM customer WHERE first_name LIKE 'A_R%';

-- world DB의 country 테이블에서 name 열의 데이터가 5글자인 데이터를 조회하는 커리를 작성하세요
USE world;

SELECT * FROM country WHERE Name LIKE '_____';

-- ---------------------------------------------------------------------------
-- GROUP BY
USE sakila;

-- special_features 열의 데이터를 그룹화
SELECT special_features FROM film GROUP BY special_features;

-- COUNT 함수로 그룹에 속한 데이터 개수 세기
SELECT special_features, COUNT(*) AS cnt FROM film GROUP BY special_features;

-- rating 열에서 G인 데이터만 필터링
SELECT special_features, rating
FROM film
GROUP BY special_features, rating
HAVING rating = 'G';

-- special_features 열에서 데이터 개수가 70보다 큰 것만 필터링
SELECT special_features, COUNT(*) AS cnt
FROM film
GROUP BY special_features
HAVING cnt >70;

-- ----------------------------------------------------------------------------
-- DISTINCT 문에 COUNT 함수를 사용할 경우
/* SELECT DISTINCT special_features, rating, COUNT(*) AS cnt FROM film;

GROUP BY special_features, rating; */


-- 두 열의 데이터 중복 제거
SELECT DISTINCT special_features, rating FROM film;
 
-- ----------------------------------------------------------------------------
-- 서브 쿼리

-- 단일 행 서브 쿼리 적용
SELECT * FROM customer
WHERE customer_id = (SELECT customer_id FROM customer WHERE first_name = 'ROSA');

-- IN을 활용한 다중 행 서브 쿼리 적용
SELECT * FROM customer
WHERE customer_id IN (SELECT customer_id FROM customer WHERE first_name IN ('ROSA', 'ANA'));

-- =ANY를 활용한 서브 쿼리 적용
SELECT * FROM customer
WHERE customer_id = ANY (SELECT customer_id FROM customer WHERE first_name IN('ROSA', 'ANA'));

-- EXISTS를 활용한 서브 쿼리 적용 : TRUE를 반환하는 경우
SELECT * FROM customer
WHERE EXISTS (SELECT customer_id FROM customer WHERE first_name IN('ROSA', 'ANA'));

 -- 테이블 조인
 SELECT a.film_id, a.title, a.special_features, c.name
 FROM film AS a
 INNER JOIN film_category AS b ON a.film_id = b.film_id
 INNER JOIN category AS c ON b.category_id = c.category_id
 WHERE a.film_id > 10 AND a.film_id < 20;
 
 -- FROM 문에 서브 쿼리 적용
 SELECT a.film_id, a.title, a.special_features, x.name
 FROM film AS a
 INNER JOIN(SELECT b.film_id, c.name
			FROM film_category AS b
			INNER JOIN category AS c ON b.category_id = c.category_id
            WHERE b.film_id > 10 AND b.film_id < 20
            )AS x ON a.film_id = x.film_id;
            
-- SELECT 문에 서브 쿼리 적용
SELECT a.film_id, a.title, a.special_features,
		(SELECT c.name FROM film_category as b
         INNER JOIN category AS c
         ON b.category_id = c.category_id
         WHERE a.film_id = b.film_id)
         AS name
FROM film AS a
WHERE a.film_id > 10 AND a.film_id < 20;

-- -----------------------------------------------------------------------------------
-- 문자열 함수

-- CONCAT 함수로 열 이름과 문자열 연결
SELECT CONCAT(first_name, ',', last_name) AS cusotomer_name FROM customer;

-- CONCAT_WS 함수로 구분자 지정
SELECT CONCAT_WS(',', first_name, last_name, email) AS customer_name FROM customer;

-- 문자열을 부호 없는 정수형으로 변경
-- 
SELECT
-- MySQL이 알아서 문자열을 숫자로 자동 변환
4 / '2',
4 + '2',
-- 처음부터 숫자
4 / 2,
-- 사용자가 문자열을 숫자로 명시적 변환
-- CAST (값 AS 바꿀 자료형) -> 값을 다른 자료형으로 바꾸는 형변환 함수
4 / CAST('2' AS UNSIGNED);
 
-- NOW 함수로 현재 날짜와 시간 출력
 SELECT NOW();
 
 -- CAST 함수로 날짜형을 숫자형으로 변환
 SELECT CAST(NOW() AS SIGNED);
 
 -- CAST 함수로 숫자형을 날짜형으로 변환
 SELECT CAST(20230819 AS DATE);
 
 -- CAST 함수로 숫자형을 문자열로 변환
 SELECT CAST(20230819 AS CHAR);
 
 -- CONVERT 함수로 날짜형을 정수형으로 변환
 SELECT CONVERT(NOW(), SIGNED);
 
 -- CONVERT 함수로 숫자형을 날짜형으로 변환
 SELECT CONVERT(20230819, DATE);

-- CHAR로 데이터 길이 지정
SELECT CONVERT(20230819,CHAR(5));
-- 짤려서 20230 까지만 조회된다

-- 오버플로우 발생 예
-- MySQL에서 자료형을 자동으로 선택해줌(크기에 알맞게) 단, 전부 SIGNED로 (부호 있는)
SELECT 9223372036854775807 + 1;
-- 정수형 자료형 가장 큰 BIGINT 보다 커서 오버플로우 발생

-- CAST 함수로 오버플로 방지
SELECT CAST(9223372036854775807 AS UNSIGNED);

-- CONVERT 함수로 오버플로우 방지
SELECT CONVERT(9223372036854775807, UNSIGNED) + 1;

-- --------------------------------------------------------------------------
-- 문자열 함수 : IFNULL, COALESCE, STRDMP

CREATE TABLE doit_null(
col_1 INT,
col_2 VARCHAR(10),
col_3 VARCHAR(10),
col_4 VARCHAR(10),
col_5 VARCHAR(10)
);

INSERT INTO doit_null VALUES (1, NULL, 'col_3', 'col_4', 'col_5');
INSERT INTO doit_null VALUES (2, NULL, NULL, NULL, 'col_5');
INSERT INTO doit_null VALUES (3, NULL, NULL, NULL, NULL);
SELECT * FROM doit_null;

-- IFNULL 함수로 col_2 열의 NULL 대체
SELECT col_1, IFNULL(col_2, '') AS col_2, col_3, col_4, col_5
FROM doit_null WHERE col_1 = 1;

-- IFNULL 함수로 col_3 열의 NULL 대체
SELECT col_1, IFNULL(col_2, col_3) AS col_2, col_3, col_4, col_5
FROM doit_null WHERE col_1 = 1;

-- COALESCE 함수로 NULL을 다른 데이터로 대체 : 마지막 인자가 데이터이 있는경우
SELECT col_1, COALESCE(col_2, col_3, col_4, col_5)
FROM doit_null WHERE col_1 = 2;

-- COALESCE 함수로 NULL을 다른 데이터로 대체 : 마지막 인자에도 NULL이 있는 경우
SELECT col_1, COALESCE(col_2, col_3, col_4, col_5)
FROM doit_null WHERE col_1 = 3;

-- --------------------------------------------------------------
-- 문자 조작 함수

-- LOWER 함수로 소문자를, UPPER 함수로 대문자 변경
SELECT 'Do it SQL', LOWER('Do it! SQL'), UPPER('Do it! SQL');

USE sakila;
SELECT email, LOWER(email), UPPER(email) FROM customer;

-- LTRIM 함수로 왼쪽 공백 제거
SELECT ' Do it! MySQL ', LTRIM(' Do it! MySQL ');

-- RTRIN 함수로 오른쪽 공백 제거
SELECT ' Do it! MySQL ', RTRIM(' Do it! MySQL ');

-- TRIM 함수로 양쪽 공백 제거
SELECT ' Do it! MySQL ', TRIM(' Do it! MySQL ');

-- TRIM 함수로 양쪽 문자 제거
SELECT TRIM(BOTH '#' FROM '#Do it! MySQL#');

-- LENGTH 함수로 문자열 크기 반환
SELECT LENGTH('Do it! MySQL'), LENGTH('두잇 마이에스큐엘');

-- LENGTH 함수로 다양한 문자의 크기 반환
SELECT LENGTH('A'), LENGTH('강'), LENGTH('漢'), LENGTH('◁'), LENGTH(' ');
-- 영문자, 공백 1바이트
-- 한글, 한자, 특수기호 3바이트

-- CHAR_LENGTH 함수로 문자열의 개수 반환
SELECT CHAR_LENGTH('Do it! MySQL'), CHAR_LENGTH('두잇 마이에스큐엘');
-- LENGTH 와 CHAR_LENGTH의 차이

-- POSITION 함수로 특정 문자까지의 크기 반환
SELECT 'Do it! SQL', POSITION('!' IN 'Do it! MySQL');

-- 탐색 문자가 없는 경우
SELECT 'Do it! SQL', POSITION('#' IN 'Do it! MySQL');
-- 0으로 출력됨

-- LEFT와 RIGHT 함수로 왼쪽과 오른쪽 2개의 문자열 반환
SELECT 'Do it! SQL', LEFT('Do it! SQL', 2), RIGHT('Do it! SQL', 2);
-- 엑셀과 똑같음

-- SUBSTRING 함수로 지정한 범위의 문자열 반환
SELECT 'Do it! SQL', SUBSTRING('Do it! SQL', 4, 2);
-- 엑셀에서 mid랑 똑같음, MySQL에 MID와도 같다

-- SUBSTRING 함수에 열 이름 전달
SELECT first_name, SUBSTRING(first_name, 2, 3) FROM customer;

-- REPLACE 함수로 문자 변경
SELECT first_name, REPLACE(first_name, 'A', 'C')
FROM customer WHERE first_name LIKE 'A%';

-- REPEAT 함수로 문자 반복
SELECT REPEAT('0', 10);
-- 0을 10번 반복

-- REPEAT 과 PEPLACE 함수 조합
SELECT first_name, REPLACE(first_name, 'A', REPEAT('C',10))
FROM customer WHERE first_name LIKE '%A%';

-- SPACE 함수로 공백 문자 반복
SELECT CONCAT (first_name, SPACE(10), last_name) FROM customer;
-- 문자열 연결

-- REVERSE 함수로 문자열을 역순으로 반환
SELECT 'Do it! MySQL', REVERSE('Do it! MySQL');

-- REVERSE 함수와 다른 여러 조합
WITH ip_list(ip)
AS (SELECT '127.0.0.1' UNION ALL
	SELECT '127.0.0.1' UNION ALL
    SELECT '8.8.8.8' UNION ALL
    SELECT '192.200.212.113'
    )
SELECT ip, SUBSTRING(ip, 1, CHAR_LENGTH(ip) - POSITION('.' IN REVERSE(ip)))
FROM ip_list;

-- STRCMP 함수로 두 문자열을 비교 : 동일한 경우
SELECT STRCMP('Do it! MySQL', 'Do it! MySQL');

-- STRCMP 함수로 두 문자열을 비교 : 동일하지 않은 경우
SELECT STRCMP('Do it! MySQL', 'Do it! MySQL!');
--  0 : 동일하면
-- -1 : str1이 str2 보다 사전적으로 앞서는 경우
--  1 : str1이 str2 보다 사전적으로 뒤서는 경우

-- ---------------------------------------------------------------------
-- 날짜 함수

-- 날짜 함수로 현재 날짜나 시간 반환
SELECT CURRENT_DATE(), CURRENT_TIME(), CURRENT_TIMESTAMP(), NOW();

-- 정밀한 시각을 반환
SELECT CURRENT_DATE(), CURRENT_TIME(3), CURRENT_TIMESTAMP(3), NOW(3);

-- UTC_DATE, UTC_TIME, UTC_TIMESTAMP 함수로 세계 표준 날짜나 시간반환
SELECT CURRENT_TIMESTAMP(3), UTC_DATE(), UTC_TIME(3), UTC_TIMESTAMP(3);

-- DATE_ADD 함수로 1년증가한 날짜 반환
SELECT NOW(), DATE_ADD(NOW(), INTERVAL 1 YEAR);

-- DATE_ADD 함수로 1년감소한 날짜 반환
SELECT NOW(), DATE_ADD(NOW(), INTERVAL -1 YEAR);

-- DATEDIFF 함수로 날짜 간의 일수 차 반환
SELECT DATEDIFF('2023-12-31 23:59;59.99999999', '2023-01-01 00:00:00.0000000');

-- DATE_FORMAT 함수로 날짜 형식 변경
SELECT DATE_FORMAT('2023-08-20 20:23:01', '%m%d%Y');

-- GET_FORMAT 함수로 국가나 지역별 날짜 형식 확인
SELECT GET_FORMAT(DATE, 'USA') AS USA,
	   GET_FORMAT(DATE, 'JIS') AS JIS,
       GET_FORMAT(DATE, 'EUR') AS Europe,
       GET_FORMAT(DATE, 'ISO') AS ISO,
       GET_FORMAT(DATE, 'INTERNAL') AS INTERNAL;
       
-- DATE_FORMAT과 GET_FORMAT 함수 조합
SELECT DATE_FORMAT(NOW(), GET_FORMAT(DATE, 'USA')) AS USA,
	   DATE_FORMAT(NOW(), GET_FORMAT(DATE, 'JIS')) AS JIS,
       DATE_FORMAT(NOW(), GET_FORMAT(DATE, 'EUR')) AS Europe,
       DATE_FORMAT(NOW(), GET_FORMAT(DATE, 'ISO')) AS ISO,
       DATE_FORMAT(NOW(), GET_FORMAT(DATE, 'INTERNAL')) AS INTERNAL;

-- ---------------------------------------------------------------------------------
-- TEST
-- 1. world DB에서 country 테이블에서 name 열을 모두 대문자로 조회하는 쿼리를 작성하시오
USE world;
SELECT UPPER(name)
FROM country;

-- 2. world DB에서 country 테이블에서 name 열의 왼쪽, 오른쪽, 양쪽 공백을 제거하는 쿼리를 작성하세요
USE world;
SELECT LTRIM(name), RTRIM(name), TRIM(name)
FROM country;

-- 3. 현재 날짜 및 시간에서 24시간 더하는 쿼리를 작성하세요
SELECT NOW(), DATE_ADD(NOW(), INTERVAL 1 DAY);

-- -------------------------------------------------------------------------------
-- 집계 함수

-- COUNT 함수와 GROUP BY 문 조합
SELECT store_id, COUNT(*) AS cnt FROM customer GROUP BY store_id;

-- NULL을 제외한 집계 확인
SELECT COUNT(*) AS all_cnt, COUNT(address2) AS ex_null FROM address;
-- COUNT함수는 전체열이 아닌 특정열만 지정할 때 해당열에 있는 NULL값을 제외하므로, all_cnt와address2의 개수가 다르다

-- COUNT 함수와 DISTINCT 문 조합
SELECT COUNT(*), COUNT(store_id), COUNT(DISTINCT store_id) FROM customer;
-- COUNT함수는 DISTINCT를 조합하면 => 중복된 값을제외하고 COUNT 된다.

-- 암시적 형 변환으로 오버플로우 업싱 합산 결과를 반환
CREATE TABLE doit_overflow(
col_1 INT,
col_2 INT,
col_3 INT
);

INSERT INTO doit_overflow VALUES (1000000000,1000000000, 1000000000);
INSERT INTO doit_overflow VALUES (1000000000,1000000000, 1000000000);
INSERT INTO doit_overflow VALUES (1000000000,1000000000, 1000000000);

SELECT SUM(col_1) FROM doit_overflow;
-- SUM 함수로 합산시 결과가 overflow 되지만 암시적 형변환으로 DECIMAL이나 BIGINT로 합산한 결과를 반환
-- 함수의 결과 자료형은 함수가 결정한다

-- AVG 함수로 amount 열의 데이터 평균 계산
SELECT AVG(amount) FROM payment;

-- AVG 함수와 GROUP BY 문조합
SELECT customer_id, AVG(amount) FROM payment GROUP BY customer_id;

-- MIN과 MAX 함수로 amount열의 최솟값과 최댓값 조회
SELECT MIN(amount), MAX(amount) FROM payment;

-- MIN과 MAX 함수 그리고 GROUP BY문 조합
SELECT customer_id, MIN(amount), MAX(amount) FROM payment GROUP BY customer_id;

-- --------------------------------------------------------------------------------
-- 문자열 함수 : ROLLUP, STDDEV, STDDEV_SAMP

-- ROLLUP 함수로 부분합 계산
SELECT customer_id, staff_id, SUM(amount)
FROM payment
GROUP BY customer_id, staff_id WITH ROLLUP;

-- STDDEV와 STDDEV_SAMP 함수로 표준편차 계산
SELECT STDDEV(amount), STDDEV_SAMP(amount) FROM payment;

-- ----------------------------------------------------------------------------------------
-- 수학 함수

-- ABS 함수에 입력한 숫자를 절댓값으로 반환
SELECT ABS(-1.0), ABS(0.0), ABS(1.0);

-- 암시적 형 변환으로 오버플로우 없이 절댓값을 반환
SELECT ABS(-2147483648);

-- ROUND 함수로 소수점 셋째 자리까지 반올림
SELECT ROUND(99.9994, 3), ROUND(99.9995, 3);

-- --------------------------------------------------------------------------------------------
-- 순위 함수

-- ROW_NUMBER 함수로 순위 부여
SELECT
		ROW_NUMBER() OVER(ORDER BY amount DESC) AS num, customer_id, amount
FROM(
		SELECT customer_id, SUM(amount) AS amount
		FROM payment GROUP BY customer_id
		) AS x;

-- PARTITION BY 문으로 사용해 그룹별 순위 부여
SELECT staff_id,
		ROW_NUMBER() OVER(PARTITION BY staff_id ORDER BY amount DESC, customer_id ASC) AS num,
		customer_id,
		amount
FROM(
	 SELECT customer_id, staff_id, SUM(amount) AS amount
     FROM payment GROUP BY customer_id, staff_id
     ) AS x;
     
-- RNAK 함수로 순위 부여(동점은 같은 순위 부여하고 그 다음 순위는 건너뜀)
SELECT
		RANK() OVER(ORDER BY amount DESC) AS num,
        customer_id, amount
FROM(
		SELECT customer_id, SUM(amount) AS amount
        FROM payment GROUP BY customer_id
        ) AS x;
        
-- DENSE_RANK 함수로 순위 부여(동점은 같은 순위 부여하고 그 다음 순위 건너뛰지 않음)
SELECT
		DENSE_RANK() OVER(ORDER BY amount DESC) AS num,
        customer_id, amount
FROM(
		SELECT customer_id, SUM(amount) AS amount
        FROM payment GROUP BY customer_id
        ) AS x;
        
-- 내림차순으로 정렬한 결과에 NTILE 함수로 순위 부여(100개의 순위를 부여)
SELECT
		NTILE(100) OVER(ORDER BY amount DESC) AS num,
        customer_id, amount
FROM(
		SELECT customer_id, SUM(amount) AS amount
        FROM payment GROUP BY customer_id
        ) AS x;
-- NTILE 함수는 전체 행을 균등하게 나누어 1순위 그룹, 2순위 그룹에 차등으로 혜택을 지급할 때 활용하기 좋음

-- -------------------------------------------------------------------------------------
-- 분석 함수

-- LAG와 LEAD 함수로 앞뒤 행 참조
SELECT  x.payment_date,
		LAG(x.amount) OVER(ORDER BY x.payment_date ASC) AS lag_amount, amount,
        LEAD(x.amount) OVER(ORDER BY x.payment_date ASC) AS lead_amount
FROM(
		SELECT  DATE_FORMAT(payment_date, '%y-%m-%d') AS payment_date,
				SUM(amount) AS amount
        FROM payment
        GROUP BY DATE_FORMAT(payment_date, '%y-%m-%d')
        ) AS x
ORDER BY x.payment_date;
-- 하루 전날 데이터와 오늘 날짜 데이터를 비교할 때 사용 가능

-- CUME_DIST 함수로 누적 분포값 계산
SELECT  x.customer_id, x.amount,
		CUME_DIST() OVER(ORDER BY x.amount DESC)
FROM(
		SELECT customer_id, sum(amount) AS amount
        FROM payment GROUP BY customer_id
        ) AS X
ORDER BY x.amount DESC;
-- 누적분포 0초과 ~ 1이하 범위의 값을 반환, NULL값을 포함하며, NULL값은 가장 낮은 값으로 취급한다

-- PERCENT_RANK 함수로 상위 분포 순위를 계산, 어떤 고객의 결제금액이 상위 몇 퍼센트에 위치하는지 확인하는 구문
SELECT  x.customer_id, x.amount,
		PERCENT_RANK() OVER(ORDER BY x.amount DESC)
FROM(
		SELECT customer_id, SUM(amount) AS amount
        FROM payment GROUP BY customer_id
        ) AS X
ORDER BY x.amount DESC;
-- 상대 순위를 0이상 ~ 1이하 범위로 반환한다

-- FIRST_VALUE 함수로 가장 높은 값 조회
SELECT  x.payment_date, x.amount,
		FIRST_VALUE(x.amount) OVER (ORDER BY x.payment_date) AS f_value,
        LAST_VALUE(x.amount) OVER (ORDER BY x.payment_date RANGE BETWEEN UNBOUNDED
        PRECEDING AND UNBOUNDED FOLLOWING) AS l_value,
        x.amount - FIRST_VALUE(x.amount) OVER (ORDER BY x.payment_date) AS increase_amount
FROM(
		SELECT  date_format(payment_date, '%y-%m-%d') AS payment_date,
				SUM(amount) AS amount
        FROM payment
        GROUP BY date_format(payment_date, '%y-%m-%d')
        ) AS x
ORDER BY x.payment_date;
-- FIRST_VALUE 함수를 통해 가장 낮은 일자에 대한 amount,
-- LAST_VALUE 함수로 가장 높은 일자에 대한 amount 를 구한다
-- FIRST_VALUE의 값과 현재 값의 차이가 얼마인지를 조회하는 쿼리문
-- 즉, 첫 행을 기준으로 각 행에서의 값 차이를 구하는 쿼리문
-- 첫 행의 날짜와 매출을 기준으로 지금까지의 매출 변화를 확인할 때 사용 가능