package androidx.constraintlayout.helper.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import android.util.Log;
import android.view.View;
import androidx.constraintlayout.motion.widget.MotionHelper;
import androidx.constraintlayout.motion.widget.MotionLayout;
import androidx.constraintlayout.motion.widget.MotionScene;
import androidx.constraintlayout.widget.ConstraintSet;
import defpackage.gi1;
import defpackage.k2;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Carousel extends MotionHelper {
    public static final int TOUCH_UP_CARRY_ON = 2;
    public static final int TOUCH_UP_IMMEDIATE_STOP = 1;
    public Adapter e;
    public final ArrayList f;
    public int g;
    public int h;
    public MotionLayout i;
    public int j;
    public boolean k;
    public int l;
    public int m;
    public int n;
    public int o;
    public float p;
    public int q;
    public int r;
    public int s;
    public float t;
    public int u;
    public int v;
    public final a w;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Adapter {
        void a();

        void b();

        int count();
    }

    public Carousel(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.e = null;
        this.f = new ArrayList();
        this.g = 0;
        this.h = 0;
        this.j = -1;
        this.k = false;
        this.l = -1;
        this.m = -1;
        this.n = -1;
        this.o = -1;
        this.p = 0.9f;
        this.q = 0;
        this.r = 4;
        this.s = 1;
        this.t = 2.0f;
        this.u = -1;
        this.v = 200;
        this.w = new a(this);
        g(context, attributeSet);
    }

    public final void f(int i, boolean z) {
        MotionLayout motionLayout;
        MotionScene.Transition transition;
        if (i == -1 || (motionLayout = this.i) == null || (transition = motionLayout.getTransition(i)) == null || z == transition.isEnabled()) {
            return;
        }
        transition.setEnabled(z);
    }

    public final void g(Context context, AttributeSet attributeSet) {
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.Carousel);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.Carousel_carousel_firstView) {
                    this.j = typedArrayObtainStyledAttributes.getResourceId(index, this.j);
                } else if (index == gi1.Carousel_carousel_backwardTransition) {
                    this.l = typedArrayObtainStyledAttributes.getResourceId(index, this.l);
                } else if (index == gi1.Carousel_carousel_forwardTransition) {
                    this.m = typedArrayObtainStyledAttributes.getResourceId(index, this.m);
                } else if (index == gi1.Carousel_carousel_emptyViewsBehavior) {
                    this.r = typedArrayObtainStyledAttributes.getInt(index, this.r);
                } else if (index == gi1.Carousel_carousel_previousState) {
                    this.n = typedArrayObtainStyledAttributes.getResourceId(index, this.n);
                } else if (index == gi1.Carousel_carousel_nextState) {
                    this.o = typedArrayObtainStyledAttributes.getResourceId(index, this.o);
                } else if (index == gi1.Carousel_carousel_touchUp_dampeningFactor) {
                    this.p = typedArrayObtainStyledAttributes.getFloat(index, this.p);
                } else if (index == gi1.Carousel_carousel_touchUpMode) {
                    this.s = typedArrayObtainStyledAttributes.getInt(index, this.s);
                } else if (index == gi1.Carousel_carousel_touchUp_velocityThreshold) {
                    this.t = typedArrayObtainStyledAttributes.getFloat(index, this.t);
                } else if (index == gi1.Carousel_carousel_infinite) {
                    this.k = typedArrayObtainStyledAttributes.getBoolean(index, this.k);
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }
    }

    public int getCount() {
        Adapter adapter = this.e;
        if (adapter != null) {
            return adapter.count();
        }
        return 0;
    }

    public int getCurrentIndex() {
        return this.h;
    }

    public final void h() {
        Adapter adapter = this.e;
        if (adapter == null || this.i == null || adapter.count() == 0) {
            return;
        }
        ArrayList arrayList = this.f;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            View view = (View) arrayList.get(i);
            int i2 = (this.h + i) - this.q;
            if (this.k) {
                if (i2 < 0) {
                    int i3 = this.r;
                    if (i3 != 4) {
                        i(i3, view);
                    } else {
                        i(0, view);
                    }
                    int iCount = i2 % this.e.count();
                    Adapter adapter2 = this.e;
                    if (iCount == 0) {
                        adapter2.a();
                    } else {
                        adapter2.count();
                        int iCount2 = i2 % this.e.count();
                        adapter2.a();
                    }
                } else if (i2 >= this.e.count()) {
                    if (i2 != this.e.count() && i2 > this.e.count()) {
                        int iCount3 = i2 % this.e.count();
                    }
                    int i4 = this.r;
                    if (i4 != 4) {
                        i(i4, view);
                    } else {
                        i(0, view);
                    }
                    this.e.a();
                } else {
                    i(0, view);
                    this.e.a();
                }
            } else if (i2 < 0) {
                i(this.r, view);
            } else if (i2 >= this.e.count()) {
                i(this.r, view);
            } else {
                i(0, view);
                this.e.a();
            }
        }
        int i5 = this.u;
        if (i5 != -1 && i5 != this.h) {
            this.i.post(new k2(this, (byte) 4));
        } else if (i5 == this.h) {
            this.u = -1;
        }
        if (this.l == -1 || this.m == -1) {
            Log.w("Carousel", "No backward or forward transitions defined for Carousel!");
            return;
        }
        if (this.k) {
            return;
        }
        int iCount4 = this.e.count();
        int i6 = this.h;
        int i7 = this.l;
        if (i6 == 0) {
            f(i7, false);
        } else {
            f(i7, true);
            this.i.setTransition(this.l);
        }
        int i8 = this.h;
        int i9 = iCount4 - 1;
        int i10 = this.m;
        if (i8 == i9) {
            f(i10, false);
        } else {
            f(i10, true);
            this.i.setTransition(this.m);
        }
    }

    public final void i(int i, View view) {
        ConstraintSet.Constraint constraint;
        MotionLayout motionLayout = this.i;
        if (motionLayout == null) {
            return;
        }
        for (int i2 : motionLayout.getConstraintSetIds()) {
            ConstraintSet constraintSet = this.i.getConstraintSet(i2);
            if (constraintSet != null && (constraint = constraintSet.getConstraint(view.getId())) != null) {
                constraint.propertySet.mVisibilityMode = 1;
                view.setVisibility(i);
            }
        }
    }

    public boolean isInfinite() {
        return this.k;
    }

    public void jumpToIndex(int i) {
        this.h = Math.max(0, Math.min(getCount() - 1, i));
        refresh();
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        if (getParent() instanceof MotionLayout) {
            MotionLayout motionLayout = (MotionLayout) getParent();
            ArrayList arrayList = this.f;
            arrayList.clear();
            for (int i = 0; i < this.mCount; i++) {
                int i2 = this.mIds[i];
                View viewById = motionLayout.getViewById(i2);
                if (this.j == i2) {
                    this.q = i;
                }
                arrayList.add(viewById);
            }
            this.i = motionLayout;
            if (this.s == 2) {
                MotionScene.Transition transition = motionLayout.getTransition(this.m);
                if (transition != null) {
                    transition.setOnTouchUp(5);
                }
                MotionScene.Transition transition2 = this.i.getTransition(this.l);
                if (transition2 != null) {
                    transition2.setOnTouchUp(5);
                }
            }
            h();
        }
    }

    @Override // android.view.View
    public final void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        this.f.clear();
    }

    @Override // androidx.constraintlayout.motion.widget.MotionHelper, androidx.constraintlayout.motion.widget.MotionLayout.TransitionListener
    public final void onTransitionCompleted(MotionLayout motionLayout, int i) {
        int i2 = this.h;
        this.g = i2;
        if (i == this.o) {
            i2++;
            this.h = i2;
        } else if (i == this.n) {
            i2--;
            this.h = i2;
        }
        boolean z = this.k;
        Adapter adapter = this.e;
        int iCount = 0;
        if (z) {
            if (i2 >= adapter.count()) {
                this.h = 0;
            }
            iCount = this.h;
            if (iCount < 0) {
                iCount = this.e.count() - 1;
                this.h = iCount;
            }
        } else {
            if (i2 >= adapter.count()) {
                this.h = this.e.count() - 1;
            }
            int i3 = this.h;
            if (i3 < 0) {
                this.h = 0;
            } else {
                iCount = i3;
            }
        }
        if (this.g != iCount) {
            this.i.post(this.w);
        }
    }

    public void refresh() {
        ArrayList arrayList = this.f;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            View view = (View) arrayList.get(i);
            if (this.e.count() == 0) {
                i(this.r, view);
            } else {
                i(0, view);
            }
        }
        this.i.rebuildScene();
        h();
    }

    public void setAdapter(Adapter adapter) {
        this.e = adapter;
    }

    public void setInfinite(boolean z) {
        this.k = z;
    }

    public void transitionToIndex(int i, int i2) {
        this.u = Math.max(0, Math.min(getCount() - 1, i));
        int iMax = Math.max(0, i2);
        this.v = iMax;
        this.i.setTransitionDuration(iMax);
        int i3 = this.h;
        MotionLayout motionLayout = this.i;
        if (i < i3) {
            motionLayout.transitionToState(this.n, this.v);
        } else {
            motionLayout.transitionToState(this.o, this.v);
        }
    }

    public Carousel(Context context) {
        super(context);
        this.e = null;
        this.f = new ArrayList();
        this.g = 0;
        this.h = 0;
        this.j = -1;
        this.k = false;
        this.l = -1;
        this.m = -1;
        this.n = -1;
        this.o = -1;
        this.p = 0.9f;
        this.q = 0;
        this.r = 4;
        this.s = 1;
        this.t = 2.0f;
        this.u = -1;
        this.v = 200;
        this.w = new a(this);
    }

    public Carousel(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.e = null;
        this.f = new ArrayList();
        this.g = 0;
        this.h = 0;
        this.j = -1;
        this.k = false;
        this.l = -1;
        this.m = -1;
        this.n = -1;
        this.o = -1;
        this.p = 0.9f;
        this.q = 0;
        this.r = 4;
        this.s = 1;
        this.t = 2.0f;
        this.u = -1;
        this.v = 200;
        this.w = new a(this);
        g(context, attributeSet);
    }

    @Override // androidx.constraintlayout.motion.widget.MotionHelper, androidx.constraintlayout.motion.widget.MotionLayout.TransitionListener
    public final void onTransitionChange(MotionLayout motionLayout, int i, int i2, float f) {
    }
}
