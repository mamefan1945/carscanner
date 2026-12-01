package com.google.android.material.appbar;

import android.content.Context;
import android.util.AttributeSet;
import android.view.MotionEvent;
import android.view.VelocityTracker;
import android.view.View;
import android.view.ViewConfiguration;
import android.widget.OverScroller;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.view.ViewCompat;
import defpackage.y23;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
abstract class HeaderBehavior<V extends View> extends ViewOffsetBehavior<V> {
    public g d;
    public OverScroller e;
    public boolean f;
    public int g;
    public int h;
    public int i;
    public VelocityTracker j;

    public HeaderBehavior() {
        this.g = -1;
        this.i = -1;
    }

    public boolean b(View view) {
        return false;
    }

    public int c(View view) {
        return -view.getHeight();
    }

    public int d(View view) {
        return view.getHeight();
    }

    public int f(CoordinatorLayout coordinatorLayout, View view, int i, int i2, int i3) {
        int i4;
        int topAndBottomOffset = getTopAndBottomOffset();
        if (i2 == 0 || topAndBottomOffset < i2 || topAndBottomOffset > i3 || topAndBottomOffset == (i4 = y23.i(i, i2, i3))) {
            return 0;
        }
        setTopAndBottomOffset(i4);
        return topAndBottomOffset - i4;
    }

    public final void g(CoordinatorLayout coordinatorLayout, View view, int i) {
        f(coordinatorLayout, view, i, Integer.MIN_VALUE, Integer.MAX_VALUE);
    }

    /* JADX WARN: Code duplicated, block: B:21:0x0046  */
    /* JADX WARN: Code duplicated, block: B:26:0x0060  */
    /* JADX WARN: Code duplicated, block: B:29:0x0065  */
    /* JADX WARN: Code duplicated, block: B:31:0x0071  */
    /* JADX WARN: Code duplicated, block: B:40:0x008b  */
    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onInterceptTouchEvent(CoordinatorLayout coordinatorLayout, V v, MotionEvent motionEvent) {
        VelocityTracker velocityTracker;
        int y;
        boolean z;
        OverScroller overScroller;
        int iFindPointerIndex;
        if (this.i < 0) {
            this.i = ViewConfiguration.get(coordinatorLayout.getContext()).getScaledTouchSlop();
        }
        if (motionEvent.getActionMasked() == 2 && this.f) {
            int i = this.g;
            if (i != -1 && (iFindPointerIndex = motionEvent.findPointerIndex(i)) != -1) {
                int y2 = (int) motionEvent.getY(iFindPointerIndex);
                if (Math.abs(y2 - this.h) > this.i) {
                    this.h = y2;
                    return true;
                }
                if (motionEvent.getActionMasked() == 0) {
                    this.g = -1;
                    int x = (int) motionEvent.getX();
                    y = (int) motionEvent.getY();
                    if (b(v)) {
                        z = false;
                    } else {
                        z = false;
                    }
                    this.f = z;
                    if (z) {
                        this.h = y;
                        this.g = motionEvent.getPointerId(0);
                        if (this.j == null) {
                            this.j = VelocityTracker.obtain();
                        }
                        overScroller = this.e;
                        if (overScroller != null) {
                            this.e.abortAnimation();
                            return true;
                        }
                    }
                }
                velocityTracker = this.j;
                if (velocityTracker != null) {
                    velocityTracker.addMovement(motionEvent);
                }
            }
        } else {
            if (motionEvent.getActionMasked() == 0) {
                this.g = -1;
                int x2 = (int) motionEvent.getX();
                y = (int) motionEvent.getY();
                if (b(v) || !coordinatorLayout.isPointInChildBounds(v, x2, y)) {
                    z = false;
                } else {
                    z = true;
                }
                this.f = z;
                if (z) {
                    this.h = y;
                    this.g = motionEvent.getPointerId(0);
                    if (this.j == null) {
                        this.j = VelocityTracker.obtain();
                    }
                    overScroller = this.e;
                    if (overScroller != null && !overScroller.isFinished()) {
                        this.e.abortAnimation();
                        return true;
                    }
                }
            }
            velocityTracker = this.j;
            if (velocityTracker != null) {
                velocityTracker.addMovement(motionEvent);
            }
        }
        return false;
    }

    /* JADX WARN: Code duplicated, block: B:37:0x00c6  */
    /* JADX WARN: Code duplicated, block: B:40:0x00cf  */
    /* JADX WARN: Code duplicated, block: B:43:0x00d6 A[ADDED_TO_REGION] */
    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onTouchEvent(CoordinatorLayout coordinatorLayout, V v, MotionEvent motionEvent) {
        boolean z;
        VelocityTracker velocityTracker;
        VelocityTracker velocityTracker2;
        int actionMasked = motionEvent.getActionMasked();
        if (actionMasked != 1) {
            if (actionMasked == 2) {
                int iFindPointerIndex = motionEvent.findPointerIndex(this.g);
                if (iFindPointerIndex != -1) {
                    int y = (int) motionEvent.getY(iFindPointerIndex);
                    int i = this.h - y;
                    this.h = y;
                    f(coordinatorLayout, v, a() - i, c(v), 0);
                }
            }
            if (actionMasked != 3) {
                if (actionMasked == 6) {
                    int i2 = motionEvent.getActionIndex() == 0 ? 1 : 0;
                    this.g = motionEvent.getPointerId(i2);
                    this.h = (int) (motionEvent.getY(i2) + 0.5f);
                }
            }
            z = false;
            velocityTracker2 = this.j;
            if (velocityTracker2 != null) {
                velocityTracker2.addMovement(motionEvent);
            }
            return !this.f || z;
        }
        VelocityTracker velocityTracker3 = this.j;
        if (velocityTracker3 != null) {
            velocityTracker3.addMovement(motionEvent);
            this.j.computeCurrentVelocity(1000);
            float yVelocity = this.j.getYVelocity(this.g);
            int i3 = -d(v);
            g gVar = this.d;
            if (gVar != null) {
                v.removeCallbacks(gVar);
                this.d = null;
            }
            OverScroller overScroller = this.e;
            if (overScroller == null) {
                overScroller = new OverScroller(v.getContext());
                this.e = overScroller;
            }
            overScroller.fling(0, getTopAndBottomOffset(), 0, Math.round(yVelocity), 0, 0, i3, 0);
            if (this.e.computeScrollOffset()) {
                g gVar2 = new g(this, coordinatorLayout, v);
                this.d = gVar2;
                ViewCompat.postOnAnimation(v, gVar2);
            } else {
                e(coordinatorLayout, v);
            }
            z = true;
        }
        this.f = false;
        this.g = -1;
        velocityTracker = this.j;
        if (velocityTracker != null) {
            velocityTracker.recycle();
            this.j = null;
        }
        velocityTracker2 = this.j;
        if (velocityTracker2 != null) {
            velocityTracker2.addMovement(motionEvent);
        }
        if (this.f) {
        }
        z = false;
        this.f = false;
        this.g = -1;
        velocityTracker = this.j;
        if (velocityTracker != null) {
            velocityTracker.recycle();
            this.j = null;
        }
        velocityTracker2 = this.j;
        if (velocityTracker2 != null) {
            velocityTracker2.addMovement(motionEvent);
        }
        if (this.f) {
        }
    }

    public HeaderBehavior(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.g = -1;
        this.i = -1;
    }

    public void e(CoordinatorLayout coordinatorLayout, View view) {
    }
}
