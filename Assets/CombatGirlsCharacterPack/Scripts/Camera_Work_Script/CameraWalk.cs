using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CombatGirlsCharacterPack
{
    public class CameraWalk : MonoBehaviour
    {
        [Header("카메라 이동속도")]
        public float moveSpeed = 10.0f;
        [Header("카메라 회전 감도(마우스)")]
        public float rotateSpeed = 500.0f;
        [Header("카메라 줌 속도")]
        public float zoomSpeed = 10.0f;
        [Header("카메라 줌 최소/최댓값")]
        public float minFov = 15.0f;
        public float maxFov = 90.0f;

        protected bool isCursorVisible = true;

        protected virtual void Start()
        {

        }

        protected virtual void Update()
        {
            myCameraWalk();
        }
        protected virtual void myCameraWalk()
        {
            // WASD로 카메라 이동
            Vector2 moveAxes = GetMoveAxes();
            float horizontal = moveAxes.x * moveSpeed * Time.deltaTime;
            float vertical = moveAxes.y * moveSpeed * Time.deltaTime;
            transform.Translate(horizontal, 0, vertical);
            if (IsDownKeyHeld())
            {
                transform.Translate(0, -moveSpeed * Time.deltaTime, 0);
            }
            if (IsUpKeyHeld())
            {
                transform.Translate(0, moveSpeed * Time.deltaTime, 0);
            }
            // 마우스 휠로 확대/축소
            float fov = GetComponent<Camera>().fieldOfView;
            fov -= GetScrollDelta() * zoomSpeed;
            fov = Mathf.Clamp(fov, minFov, maxFov);
            GetComponent<Camera>().fieldOfView = fov;

            // 오른쪽 마우스로 마우스 커서 표시/숨기기
            VisibleMouse();

            // 
            if (!isCursorVisible)
            {
                Vector2 lookDelta = GetMouseLookDelta();
                float mouseX = lookDelta.x * rotateSpeed * Time.deltaTime;
                float mouseY = lookDelta.y * rotateSpeed * Time.deltaTime;

                transform.eulerAngles = new Vector3(transform.eulerAngles.x - mouseY, transform.eulerAngles.y + mouseX, 0);
            }
        }
        protected void VisibleMouse()
        {
            if (IsEscapePressed())
            {
                isCursorVisible = !isCursorVisible;
                Cursor.visible = isCursorVisible;
                Cursor.lockState = isCursorVisible ? CursorLockMode.None : CursorLockMode.Locked;
            }
        }

        protected Vector2 GetMoveAxes()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            if (kb == null) return Vector2.zero;
            float x = 0f;
            float y = 0f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
            return new Vector2(x, y);
#else
            return new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
#endif
        }

        protected bool IsDownKeyHeld()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.qKey.isPressed;
#else
            return Input.GetKey(KeyCode.Q);
#endif
        }

        protected bool IsUpKeyHeld()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.eKey.isPressed;
#else
            return Input.GetKey(KeyCode.E);
#endif
        }

        protected bool IsEscapePressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        protected float GetScrollDelta()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.scroll.ReadValue().y / 120f : 0f;
#else
            return Input.GetAxis("Mouse ScrollWheel");
#endif
        }

        protected Vector2 GetMouseLookDelta()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.delta.ReadValue() * 0.1f : Vector2.zero;
#else
            return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif
        }
    }
}