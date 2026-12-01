package com.google.android.material.bottomsheet;

import android.R;
import android.animation.ValueAnimator;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.os.Build;
import android.os.Parcelable;
import android.util.AttributeSet;
import android.util.Log;
import android.util.SparseIntArray;
import android.util.TypedValue;
import android.view.MotionEvent;
import android.view.RoundedCorner;
import android.view.VelocityTracker;
import android.view.View;
import android.view.ViewConfiguration;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.view.WindowInsets;
import androidx.activity.BackEventCompat;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;
import defpackage.ag1;
import defpackage.b2;
import defpackage.di1;
import defpackage.fw0;
import defpackage.jj1;
import defpackage.kw0;
import defpackage.lw0;
import defpackage.ml0;
import defpackage.nf1;
import defpackage.ng;
import defpackage.nx0;
import defpackage.og;
import defpackage.pg;
import defpackage.qf;
import defpackage.qg;
import defpackage.qh1;
import defpackage.rg;
import defpackage.ub2;
import defpackage.uh1;
import defpackage.vd2;
import defpackage.xe;
import defpackage.z9;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BottomSheetBehavior<V extends View> extends CoordinatorLayout.Behavior<V> implements fw0 {
    public static final int PEEK_HEIGHT_AUTO = -1;
    public static final int SAVE_ALL = -1;
    public static final int SAVE_FIT_TO_CONTENTS = 2;
    public static final int SAVE_HIDEABLE = 4;
    public static final int SAVE_NONE = 0;
    public static final int SAVE_PEEK_HEIGHT = 1;
    public static final int SAVE_SKIP_COLLAPSED = 8;
    public static final int STATE_COLLAPSED = 4;
    public static final int STATE_DRAGGING = 1;
    public static final int STATE_EXPANDED = 3;
    public static final int STATE_HALF_EXPANDED = 6;
    public static final int STATE_HIDDEN = 5;
    public static final int STATE_SETTLING = 2;
    public static final int h0 = uh1.Widget_Design_BottomSheet_Modal;
    public boolean A;
    public final rg B;
    public ValueAnimator C;
    public int D;
    public int E;
    public int F;
    public float G;
    public int H;
    public final float I;
    public boolean J;
    public boolean K;
    public boolean L;
    public int M;
    public int N;
    public ub2 O;
    public boolean P;
    public int Q;
    public boolean R;
    public float S;
    public int T;
    public int U;
    public int V;
    public WeakReference W;
    public WeakReference X;
    public final ArrayList Y;
    public VelocityTracker Z;
    public int a;
    public lw0 a0;
    public boolean b;
    public int b0;
    public boolean c;
    public int c0;
    public final float d;
    public boolean d0;
    public int e;
    public HashMap e0;
    public int f;
    public final SparseIntArray f0;
    public boolean g;
    public final og g0;
    public int h;
    public final int i;
    public final MaterialShapeDrawable j;
    public final ColorStateList k;
    public int l;
    public int m;
    public int n;
    public boolean o;
    public final boolean p;
    public final boolean q;
    public final boolean r;
    public final boolean s;
    public final boolean t;
    public final boolean u;
    public final boolean v;
    public int w;
    public int x;
    public boolean y;
    public final ShapeAppearanceModel z;

    public BottomSheetBehavior(Context context, AttributeSet attributeSet) {
        int i;
        super(context, attributeSet);
        this.a = 0;
        byte b = 1;
        this.b = true;
        this.c = false;
        this.l = -1;
        this.m = -1;
        this.B = new rg(this);
        this.G = 0.5f;
        this.I = -1.0f;
        this.L = true;
        this.M = 4;
        this.N = 4;
        this.S = 0.1f;
        this.Y = new ArrayList();
        this.c0 = -1;
        this.f0 = new SparseIntArray();
        this.g0 = new og(this);
        this.i = context.getResources().getDimensionPixelSize(ag1.mtrl_min_touch_target_size);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, di1.BottomSheetBehavior_Layout);
        int i2 = di1.BottomSheetBehavior_Layout_backgroundTint;
        if (typedArrayObtainStyledAttributes.hasValue(i2)) {
            this.k = nx0.b(context, typedArrayObtainStyledAttributes, i2);
        }
        if (typedArrayObtainStyledAttributes.hasValue(di1.BottomSheetBehavior_Layout_shapeAppearance)) {
            this.z = ShapeAppearanceModel.builder(context, attributeSet, nf1.bottomSheetStyle, h0).build();
        }
        ShapeAppearanceModel shapeAppearanceModel = this.z;
        if (shapeAppearanceModel != null) {
            MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable(shapeAppearanceModel);
            this.j = materialShapeDrawable;
            materialShapeDrawable.initializeElevationOverlay(context);
            ColorStateList colorStateList = this.k;
            if (colorStateList != null) {
                this.j.setFillColor(colorStateList);
            } else {
                TypedValue typedValue = new TypedValue();
                context.getTheme().resolveAttribute(R.attr.colorBackground, typedValue, true);
                this.j.setTint(typedValue.data);
            }
        }
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(b(), 1.0f);
        this.C = valueAnimatorOfFloat;
        valueAnimatorOfFloat.setDuration(500L);
        this.C.addUpdateListener(new xe(this, b));
        this.I = typedArrayObtainStyledAttributes.getDimension(di1.BottomSheetBehavior_Layout_android_elevation, -1.0f);
        int i3 = di1.BottomSheetBehavior_Layout_android_maxWidth;
        if (typedArrayObtainStyledAttributes.hasValue(i3)) {
            setMaxWidth(typedArrayObtainStyledAttributes.getDimensionPixelSize(i3, -1));
        }
        int i4 = di1.BottomSheetBehavior_Layout_android_maxHeight;
        if (typedArrayObtainStyledAttributes.hasValue(i4)) {
            setMaxHeight(typedArrayObtainStyledAttributes.getDimensionPixelSize(i4, -1));
        }
        int i5 = di1.BottomSheetBehavior_Layout_behavior_peekHeight;
        TypedValue typedValuePeekValue = typedArrayObtainStyledAttributes.peekValue(i5);
        if (typedValuePeekValue == null || (i = typedValuePeekValue.data) != -1) {
            setPeekHeight(typedArrayObtainStyledAttributes.getDimensionPixelSize(i5, -1));
        } else {
            setPeekHeight(i);
        }
        setHideable(typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_behavior_hideable, false));
        setGestureInsetBottomIgnored(typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_gestureInsetBottomIgnored, false));
        setFitToContents(typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_behavior_fitToContents, true));
        setSkipCollapsed(typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_behavior_skipCollapsed, false));
        setDraggable(typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_behavior_draggable, true));
        setSaveFlags(typedArrayObtainStyledAttributes.getInt(di1.BottomSheetBehavior_Layout_behavior_saveFlags, 0));
        setHalfExpandedRatio(typedArrayObtainStyledAttributes.getFloat(di1.BottomSheetBehavior_Layout_behavior_halfExpandedRatio, 0.5f));
        int i6 = di1.BottomSheetBehavior_Layout_behavior_expandedOffset;
        TypedValue typedValuePeekValue2 = typedArrayObtainStyledAttributes.peekValue(i6);
        if (typedValuePeekValue2 == null || typedValuePeekValue2.type != 16) {
            setExpandedOffset(typedArrayObtainStyledAttributes.getDimensionPixelOffset(i6, 0));
        } else {
            setExpandedOffset(typedValuePeekValue2.data);
        }
        setSignificantVelocityThreshold(typedArrayObtainStyledAttributes.getInt(di1.BottomSheetBehavior_Layout_behavior_significantVelocityThreshold, 500));
        this.p = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_paddingBottomSystemWindowInsets, false);
        this.q = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_paddingLeftSystemWindowInsets, false);
        this.r = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_paddingRightSystemWindowInsets, false);
        this.s = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_paddingTopSystemWindowInsets, true);
        this.t = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_marginLeftSystemWindowInsets, false);
        this.u = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_marginRightSystemWindowInsets, false);
        this.v = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_marginTopSystemWindowInsets, false);
        this.y = typedArrayObtainStyledAttributes.getBoolean(di1.BottomSheetBehavior_Layout_shouldRemoveExpandedCorners, true);
        typedArrayObtainStyledAttributes.recycle();
        this.d = ViewConfiguration.get(context).getScaledMaximumFlingVelocity();
    }

    public static View f(View view) {
        if (view.getVisibility() != 0) {
            return null;
        }
        if (ViewCompat.isNestedScrollingEnabled(view)) {
            return view;
        }
        if (!(view instanceof ViewGroup)) {
            return null;
        }
        ViewGroup viewGroup = (ViewGroup) view;
        int childCount = viewGroup.getChildCount();
        for (int i = 0; i < childCount; i++) {
            View viewF = f(viewGroup.getChildAt(i));
            if (viewF != null) {
                return viewF;
            }
        }
        return null;
    }

    public static <V extends View> BottomSheetBehavior<V> from(V v) {
        ViewGroup.LayoutParams layoutParams = v.getLayoutParams();
        if (!(layoutParams instanceof CoordinatorLayout.LayoutParams)) {
            jj1.h("The view is not a child of CoordinatorLayout");
            return null;
        }
        CoordinatorLayout.Behavior behavior = ((CoordinatorLayout.LayoutParams) layoutParams).getBehavior();
        if (behavior instanceof BottomSheetBehavior) {
            return (BottomSheetBehavior) behavior;
        }
        jj1.h("The view is not associated with BottomSheetBehavior");
        return null;
    }

    public static int g(int i, int i2, int i3, int i4) {
        int childMeasureSpec = ViewGroup.getChildMeasureSpec(i, i2, i4);
        if (i3 == -1) {
            return childMeasureSpec;
        }
        int mode = View.MeasureSpec.getMode(childMeasureSpec);
        int size = View.MeasureSpec.getSize(childMeasureSpec);
        if (mode == 1073741824) {
            return View.MeasureSpec.makeMeasureSpec(Math.min(size, i3), BasicMeasure.EXACTLY);
        }
        if (size != 0) {
            i3 = Math.min(size, i3);
        }
        return View.MeasureSpec.makeMeasureSpec(i3, Integer.MIN_VALUE);
    }

    public final void a() {
        int iC = c();
        boolean z = this.b;
        int i = this.V;
        if (z) {
            this.H = Math.max(i - iC, this.E);
        } else {
            this.H = i - iC;
        }
    }

    public void addBottomSheetCallback(BottomSheetCallback bottomSheetCallback) {
        ArrayList arrayList = this.Y;
        if (arrayList.contains(bottomSheetCallback)) {
            return;
        }
        arrayList.add(bottomSheetCallback);
    }

    /* JADX WARN: Code duplicated, block: B:21:0x0042  */
    public final float b() {
        WeakReference weakReference;
        WindowInsets rootWindowInsets;
        float f;
        float f2 = qf.HUE_RED;
        MaterialShapeDrawable materialShapeDrawable = this.j;
        if (materialShapeDrawable != null && (weakReference = this.W) != null && weakReference.get() != null && Build.VERSION.SDK_INT >= 31) {
            View view = (View) this.W.get();
            if (i() && (rootWindowInsets = view.getRootWindowInsets()) != null) {
                float topLeftCornerResolvedSize = materialShapeDrawable.getTopLeftCornerResolvedSize();
                RoundedCorner roundedCorner = rootWindowInsets.getRoundedCorner(0);
                if (roundedCorner != null) {
                    float radius = roundedCorner.getRadius();
                    if (radius <= qf.HUE_RED || topLeftCornerResolvedSize <= qf.HUE_RED) {
                        f = 0.0f;
                    } else {
                        f = radius / topLeftCornerResolvedSize;
                    }
                } else {
                    f = 0.0f;
                }
                float topRightCornerResolvedSize = materialShapeDrawable.getTopRightCornerResolvedSize();
                RoundedCorner roundedCorner2 = rootWindowInsets.getRoundedCorner(1);
                if (roundedCorner2 != null) {
                    float radius2 = roundedCorner2.getRadius();
                    if (radius2 > qf.HUE_RED && topRightCornerResolvedSize > qf.HUE_RED) {
                        f2 = radius2 / topRightCornerResolvedSize;
                    }
                }
                return Math.max(f, f2);
            }
        }
        return qf.HUE_RED;
    }

    public final int c() {
        int iMin;
        int i;
        int i2;
        if (this.g) {
            iMin = Math.min(Math.max(this.h, this.V - ((this.U * 9) / 16)), this.T);
            i = this.w;
        } else {
            if (!this.o && !this.p && (i2 = this.n) > 0) {
                return Math.max(this.f, i2 + this.i);
            }
            iMin = this.f;
            i = this.w;
        }
        return iMin + i;
    }

    public float calculateSlideOffset() {
        WeakReference weakReference = this.W;
        if (weakReference == null || weakReference.get() == null) {
            return -1.0f;
        }
        return d(((View) this.W.get()).getTop());
    }

    @Override // defpackage.fw0
    public void cancelBackProgress() {
        lw0 lw0Var = this.a0;
        if (lw0Var == null) {
            return;
        }
        lw0Var.b();
    }

    public final float d(int i) {
        float f;
        float expandedOffset;
        int i2 = this.H;
        if (i > i2 || i2 == getExpandedOffset()) {
            int i3 = this.H;
            f = i3 - i;
            expandedOffset = this.V - i3;
        } else {
            int i4 = this.H;
            f = i4 - i;
            expandedOffset = i4 - getExpandedOffset();
        }
        return f / expandedOffset;
    }

    public void disableShapeAnimations() {
        this.C = null;
    }

    public final void e(int i) {
        View view = (View) this.W.get();
        if (view != null) {
            ArrayList arrayList = this.Y;
            if (arrayList.isEmpty()) {
                return;
            }
            float fD = d(i);
            for (int i2 = 0; i2 < arrayList.size(); i2++) {
                ((BottomSheetCallback) arrayList.get(i2)).onSlide(view, fD);
            }
        }
    }

    public int getExpandedOffset() {
        if (this.b) {
            return this.E;
        }
        return Math.max(this.D, this.s ? 0 : this.x);
    }

    public float getHalfExpandedRatio() {
        return this.G;
    }

    public float getHideFriction() {
        return this.S;
    }

    public int getLastStableState() {
        return this.N;
    }

    public int getMaxHeight() {
        return this.m;
    }

    public int getMaxWidth() {
        return this.l;
    }

    public int getPeekHeight() {
        if (this.g) {
            return -1;
        }
        return this.f;
    }

    public int getSaveFlags() {
        return this.a;
    }

    public int getSignificantVelocityThreshold() {
        return this.e;
    }

    public boolean getSkipCollapsed() {
        return this.K;
    }

    public int getState() {
        return this.M;
    }

    public final int h(int i) {
        if (i == 3) {
            return getExpandedOffset();
        }
        if (i == 4) {
            return this.H;
        }
        if (i == 5) {
            return this.V;
        }
        if (i == 6) {
            return this.F;
        }
        jj1.h(b2.j(i, "Invalid state to get top offset: "));
        return 0;
    }

    @Override // defpackage.fw0
    public void handleBackInvoked() {
        lw0 lw0Var = this.a0;
        if (lw0Var == null) {
            return;
        }
        BackEventCompat backEventCompat = lw0Var.b;
        lw0Var.b = null;
        if (backEventCompat == null || Build.VERSION.SDK_INT < 34) {
            setState(this.J ? 5 : 4);
        } else if (this.J) {
            lw0Var.d(backEventCompat, new kw0(this, (byte) 3));
        } else {
            lw0Var.e(backEventCompat);
            setState(4);
        }
    }

    public final boolean i() {
        WeakReference weakReference = this.W;
        if (weakReference != null && weakReference.get() != null) {
            int[] iArr = new int[2];
            ((View) this.W.get()).getLocationOnScreen(iArr);
            if (iArr[1] == 0) {
                return true;
            }
        }
        return false;
    }

    public boolean isDraggable() {
        return this.L;
    }

    public boolean isFitToContents() {
        return this.b;
    }

    public boolean isGestureInsetBottomIgnored() {
        return this.o;
    }

    public boolean isHideable() {
        return this.J;
    }

    public boolean isHideableWhenDragging() {
        return true;
    }

    public boolean isNestedScrollingCheckEnabled() {
        return true;
    }

    public boolean isShouldRemoveExpandedCorners() {
        return this.y;
    }

    public final void j(int i) {
        View view;
        if (this.M == i) {
            return;
        }
        this.M = i;
        if (i == 4 || i == 3 || i == 6 || (this.J && i == 5)) {
            this.N = i;
        }
        WeakReference weakReference = this.W;
        if (weakReference == null || (view = (View) weakReference.get()) == null) {
            return;
        }
        int i2 = 0;
        if (i == 3) {
            o(true);
        } else if (i == 6 || i == 5 || i == 4) {
            o(false);
        }
        n(i, true);
        while (true) {
            ArrayList arrayList = this.Y;
            if (i2 >= arrayList.size()) {
                m();
                return;
            } else {
                ((BottomSheetCallback) arrayList.get(i2)).onStateChanged(view, i);
                i2++;
            }
        }
    }

    public final boolean k(View view, float f) {
        if (this.K) {
            return true;
        }
        if (!isHideableWhenDragging() || view.getTop() < this.H) {
            return false;
        }
        return Math.abs(((f * this.S) + ((float) view.getTop())) - ((float) this.H)) / ((float) c()) > 0.5f;
    }

    public final void l(View view, int i, boolean z) {
        int iH = h(i);
        ub2 ub2Var = this.O;
        if (ub2Var == null || (!z ? ub2Var.t(view, view.getLeft(), iH) : ub2Var.r(view.getLeft(), iH))) {
            j(i);
            return;
        }
        j(2);
        n(i, true);
        this.B.a(i);
    }

    public final void m() {
        View view;
        WeakReference weakReference = this.W;
        if (weakReference == null || (view = (View) weakReference.get()) == null) {
            return;
        }
        ViewCompat.removeAccessibilityAction(view, AccessibilityNodeInfoCompat.ACTION_COLLAPSE);
        ViewCompat.removeAccessibilityAction(view, 262144);
        ViewCompat.removeAccessibilityAction(view, AccessibilityNodeInfoCompat.ACTION_DISMISS);
        SparseIntArray sparseIntArray = this.f0;
        int i = sparseIntArray.get(0, -1);
        if (i != -1) {
            ViewCompat.removeAccessibilityAction(view, i);
            sparseIntArray.delete(0);
        }
        if (!this.b && this.M != 6) {
            sparseIntArray.put(0, ViewCompat.addAccessibilityAction(view, view.getResources().getString(qh1.bottomsheet_action_expand_halfway), new pg(this, 6)));
        }
        if (this.J && isHideableWhenDragging() && this.M != 5) {
            ViewCompat.replaceAccessibilityAction(view, AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_DISMISS, null, new pg(this, 5));
        }
        int i2 = this.M;
        if (i2 == 3) {
            ViewCompat.replaceAccessibilityAction(view, AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_COLLAPSE, null, new pg(this, this.b ? 4 : 6));
            return;
        }
        if (i2 == 4) {
            ViewCompat.replaceAccessibilityAction(view, AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_EXPAND, null, new pg(this, this.b ? 3 : 6));
        } else {
            if (i2 != 6) {
                return;
            }
            ViewCompat.replaceAccessibilityAction(view, AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_COLLAPSE, null, new pg(this, 4));
            ViewCompat.replaceAccessibilityAction(view, AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_EXPAND, null, new pg(this, 3));
        }
    }

    public final void n(int i, boolean z) {
        MaterialShapeDrawable materialShapeDrawable;
        ValueAnimator valueAnimator;
        if (i == 2) {
            return;
        }
        boolean z2 = this.M == 3 && (this.y || i());
        if (this.A == z2 || (materialShapeDrawable = this.j) == null) {
            return;
        }
        this.A = z2;
        if (!z || (valueAnimator = this.C) == null) {
            ValueAnimator valueAnimator2 = this.C;
            if (valueAnimator2 != null && valueAnimator2.isRunning()) {
                this.C.cancel();
            }
            materialShapeDrawable.setInterpolation(this.A ? b() : 1.0f);
            return;
        }
        if (valueAnimator.isRunning()) {
            this.C.reverse();
        } else {
            this.C.setFloatValues(materialShapeDrawable.getInterpolation(), z2 ? b() : 1.0f);
            this.C.start();
        }
    }

    public final void o(boolean z) {
        HashMap map;
        WeakReference weakReference = this.W;
        if (weakReference == null) {
            return;
        }
        ViewParent parent = ((View) weakReference.get()).getParent();
        if (parent instanceof CoordinatorLayout) {
            CoordinatorLayout coordinatorLayout = (CoordinatorLayout) parent;
            int childCount = coordinatorLayout.getChildCount();
            if (z) {
                if (this.e0 != null) {
                    return;
                } else {
                    this.e0 = new HashMap(childCount);
                }
            }
            for (int i = 0; i < childCount; i++) {
                View childAt = coordinatorLayout.getChildAt(i);
                if (childAt != this.W.get()) {
                    if (z) {
                        this.e0.put(childAt, Integer.valueOf(childAt.getImportantForAccessibility()));
                        if (this.c) {
                            ViewCompat.setImportantForAccessibility(childAt, 4);
                        }
                    } else if (this.c && (map = this.e0) != null && map.containsKey(childAt)) {
                        ViewCompat.setImportantForAccessibility(childAt, ((Integer) this.e0.get(childAt)).intValue());
                    }
                }
            }
            if (!z) {
                this.e0 = null;
            } else if (this.c) {
                ((View) this.W.get()).sendAccessibilityEvent(8);
            }
        }
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public final void onAttachedToLayoutParams(CoordinatorLayout.LayoutParams layoutParams) {
        super.onAttachedToLayoutParams(layoutParams);
        this.W = null;
        this.O = null;
        this.a0 = null;
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public final void onDetachedFromLayoutParams() {
        super.onDetachedFromLayoutParams();
        this.W = null;
        this.O = null;
        this.a0 = null;
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onInterceptTouchEvent(CoordinatorLayout coordinatorLayout, V v, MotionEvent motionEvent) {
        int i;
        ub2 ub2Var;
        if (!v.isShown() || !this.L) {
            this.P = true;
            return false;
        }
        int actionMasked = motionEvent.getActionMasked();
        if (actionMasked == 0) {
            this.b0 = -1;
            this.c0 = -1;
            VelocityTracker velocityTracker = this.Z;
            if (velocityTracker != null) {
                velocityTracker.recycle();
                this.Z = null;
            }
        }
        VelocityTracker velocityTrackerObtain = this.Z;
        if (velocityTrackerObtain == null) {
            velocityTrackerObtain = VelocityTracker.obtain();
            this.Z = velocityTrackerObtain;
        }
        velocityTrackerObtain.addMovement(motionEvent);
        if (actionMasked == 0) {
            int x = (int) motionEvent.getX();
            this.c0 = (int) motionEvent.getY();
            if (this.M != 2) {
                WeakReference weakReference = this.X;
                View view = weakReference != null ? (View) weakReference.get() : null;
                if (view != null && coordinatorLayout.isPointInChildBounds(view, x, this.c0)) {
                    this.b0 = motionEvent.getPointerId(motionEvent.getActionIndex());
                    this.d0 = true;
                }
            }
            this.P = this.b0 == -1 && !coordinatorLayout.isPointInChildBounds(v, x, this.c0);
        } else if (actionMasked == 1 || actionMasked == 3) {
            this.d0 = false;
            this.b0 = -1;
            if (this.P) {
                this.P = false;
                return false;
            }
        }
        if (this.P || (ub2Var = this.O) == null || !ub2Var.s(motionEvent)) {
            WeakReference weakReference2 = this.X;
            View view2 = weakReference2 != null ? (View) weakReference2.get() : null;
            if (actionMasked != 2 || view2 == null || this.P || this.M == 1 || coordinatorLayout.isPointInChildBounds(view2, (int) motionEvent.getX(), (int) motionEvent.getY()) || this.O == null || (i = this.c0) == -1 || Math.abs(i - motionEvent.getY()) <= this.O.b) {
                return false;
            }
        }
        return true;
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onLayoutChild(CoordinatorLayout coordinatorLayout, V v, int i) {
        if (ViewCompat.getFitsSystemWindows(coordinatorLayout) && !ViewCompat.getFitsSystemWindows(v)) {
            v.setFitsSystemWindows(true);
        }
        int i2 = 0;
        if (this.W == null) {
            this.h = coordinatorLayout.getResources().getDimensionPixelSize(ag1.design_bottom_sheet_peek_height_min);
            boolean z = (Build.VERSION.SDK_INT < 29 || isGestureInsetBottomIgnored() || this.g) ? false : true;
            if (this.p || this.q || this.r || this.t || this.u || this.v || z) {
                vd2.b(v, new ng(this, z));
            }
            ViewCompat.setWindowInsetsAnimationCallback(v, new ml0(v));
            this.W = new WeakReference(v);
            this.a0 = new lw0(v);
            MaterialShapeDrawable materialShapeDrawable = this.j;
            if (materialShapeDrawable != null) {
                ViewCompat.setBackground(v, materialShapeDrawable);
                float elevation = this.I;
                if (elevation == -1.0f) {
                    elevation = ViewCompat.getElevation(v);
                }
                materialShapeDrawable.setElevation(elevation);
            } else {
                ColorStateList colorStateList = this.k;
                if (colorStateList != null) {
                    ViewCompat.setBackgroundTintList(v, colorStateList);
                }
            }
            m();
            if (ViewCompat.getImportantForAccessibility(v) == 0) {
                ViewCompat.setImportantForAccessibility(v, 1);
            }
        }
        if (this.O == null) {
            this.O = new ub2(coordinatorLayout.getContext(), coordinatorLayout, this.g0);
        }
        int top = v.getTop();
        coordinatorLayout.onLayoutChild(v, i);
        this.U = coordinatorLayout.getWidth();
        this.V = coordinatorLayout.getHeight();
        int height = v.getHeight();
        this.T = height;
        int i3 = this.V;
        int i4 = i3 - height;
        int i5 = this.x;
        if (i4 < i5) {
            int i6 = this.m;
            if (this.s) {
                height = i6 == -1 ? i3 : Math.min(i3, i6);
                this.T = height;
            } else {
                int i7 = i3 - i5;
                height = i6 == -1 ? i7 : Math.min(i7, i6);
                this.T = height;
            }
        }
        this.E = Math.max(0, this.V - height);
        this.F = (int) ((1.0f - this.G) * this.V);
        a();
        int i8 = this.M;
        if (i8 == 3) {
            ViewCompat.offsetTopAndBottom(v, getExpandedOffset());
        } else if (i8 == 6) {
            ViewCompat.offsetTopAndBottom(v, this.F);
        } else if (this.J && i8 == 5) {
            ViewCompat.offsetTopAndBottom(v, this.V);
        } else if (i8 == 4) {
            ViewCompat.offsetTopAndBottom(v, this.H);
        } else if (i8 == 1 || i8 == 2) {
            ViewCompat.offsetTopAndBottom(v, top - v.getTop());
        }
        n(this.M, false);
        this.X = new WeakReference(f(v));
        while (true) {
            ArrayList arrayList = this.Y;
            if (i2 >= arrayList.size()) {
                return true;
            }
            ((BottomSheetCallback) arrayList.get(i2)).a(v);
            i2++;
        }
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onMeasureChild(CoordinatorLayout coordinatorLayout, V v, int i, int i2, int i3, int i4) {
        ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) v.getLayoutParams();
        v.measure(g(i, coordinatorLayout.getPaddingRight() + coordinatorLayout.getPaddingLeft() + marginLayoutParams.leftMargin + marginLayoutParams.rightMargin + i2, this.l, marginLayoutParams.width), g(i3, coordinatorLayout.getPaddingBottom() + coordinatorLayout.getPaddingTop() + marginLayoutParams.topMargin + marginLayoutParams.bottomMargin + i4, this.m, marginLayoutParams.height));
        return true;
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onNestedPreFling(CoordinatorLayout coordinatorLayout, V v, View view, float f, float f2) {
        WeakReference weakReference;
        return isNestedScrollingCheckEnabled() && (weakReference = this.X) != null && view == weakReference.get() && (this.M != 3 || super.onNestedPreFling(coordinatorLayout, v, view, f, f2));
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public void onNestedPreScroll(CoordinatorLayout coordinatorLayout, V v, View view, int i, int i2, int[] iArr, int i3) {
        if (i3 == 1) {
            return;
        }
        WeakReference weakReference = this.X;
        View view2 = weakReference != null ? (View) weakReference.get() : null;
        if (!isNestedScrollingCheckEnabled() || view == view2) {
            int top = v.getTop();
            int i4 = top - i2;
            if (i2 > 0) {
                if (i4 < getExpandedOffset()) {
                    int expandedOffset = top - getExpandedOffset();
                    iArr[1] = expandedOffset;
                    ViewCompat.offsetTopAndBottom(v, -expandedOffset);
                    j(3);
                } else {
                    if (!this.L) {
                        return;
                    }
                    iArr[1] = i2;
                    ViewCompat.offsetTopAndBottom(v, -i2);
                    j(1);
                }
            } else if (i2 < 0 && !view.canScrollVertically(-1)) {
                if (i4 > this.H && (!isHideable() || !isHideableWhenDragging())) {
                    int i5 = top - this.H;
                    iArr[1] = i5;
                    ViewCompat.offsetTopAndBottom(v, -i5);
                    j(4);
                } else {
                    if (!this.L) {
                        return;
                    }
                    iArr[1] = i2;
                    ViewCompat.offsetTopAndBottom(v, -i2);
                    j(1);
                }
            }
            e(v.getTop());
            this.Q = i2;
            this.R = true;
        }
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public void onRestoreInstanceState(CoordinatorLayout coordinatorLayout, V v, Parcelable parcelable) {
        qg qgVar = (qg) parcelable;
        super.onRestoreInstanceState(coordinatorLayout, v, qgVar.a);
        int i = this.a;
        if (i != 0) {
            if (i == -1 || (i & 1) == 1) {
                this.f = qgVar.c;
            }
            if (i == -1 || (i & 2) == 2) {
                this.b = qgVar.d;
            }
            if (i == -1 || (i & 4) == 4) {
                this.J = qgVar.e;
            }
            if (i == -1 || (i & 8) == 8) {
                this.K = qgVar.f;
            }
        }
        int i2 = qgVar.b;
        if (i2 == 1 || i2 == 2) {
            this.M = 4;
            this.N = 4;
        } else {
            this.M = i2;
            this.N = i2;
        }
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public Parcelable onSaveInstanceState(CoordinatorLayout coordinatorLayout, V v) {
        return new qg(super.onSaveInstanceState(coordinatorLayout, v), this);
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onStartNestedScroll(CoordinatorLayout coordinatorLayout, V v, View view, View view2, int i, int i2) {
        this.Q = 0;
        this.R = false;
        return (i & 2) != 0;
    }

    /* JADX WARN: Code duplicated, block: B:32:0x005a  */
    /* JADX WARN: Code duplicated, block: B:34:0x005f  */
    /* JADX WARN: Code duplicated, block: B:36:0x0067  */
    /* JADX WARN: Code duplicated, block: B:39:0x0079  */
    /* JADX WARN: Code duplicated, block: B:41:0x007d  */
    /* JADX WARN: Code duplicated, block: B:44:0x0088  */
    /* JADX WARN: Code duplicated, block: B:47:0x008f  */
    /* JADX WARN: Code duplicated, block: B:50:0x009f  */
    /* JADX WARN: Code duplicated, block: B:52:0x00a3  */
    /* JADX WARN: Code duplicated, block: B:53:0x00a5  */
    /* JADX WARN: Code duplicated, block: B:55:0x00ba  */
    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public void onStopNestedScroll(CoordinatorLayout coordinatorLayout, V v, View view, int i) {
        int top;
        int top2;
        int i2;
        float yVelocity;
        WeakReference weakReference;
        int i3 = 3;
        if (v.getTop() == getExpandedOffset()) {
            j(3);
            return;
        }
        if (!isNestedScrollingCheckEnabled() || ((weakReference = this.X) != null && view == weakReference.get() && this.R)) {
            if (this.Q > 0) {
                if (!this.b && v.getTop() > this.F) {
                    i3 = 6;
                }
            } else if (this.J) {
                VelocityTracker velocityTracker = this.Z;
                if (velocityTracker == null) {
                    yVelocity = qf.HUE_RED;
                } else {
                    velocityTracker.computeCurrentVelocity(1000, this.d);
                    yVelocity = this.Z.getYVelocity(this.b0);
                }
                if (k(v, yVelocity)) {
                    i3 = 5;
                } else if (this.Q == 0) {
                    top2 = v.getTop();
                    if (this.b) {
                        i2 = this.F;
                        if (top2 < i2) {
                            if (top2 >= Math.abs(top2 - this.H)) {
                                if (shouldSkipHalfExpandedStateWhenDragging()) {
                                    i3 = 4;
                                } else {
                                    i3 = 6;
                                }
                            }
                        } else if (Math.abs(top2 - i2) < Math.abs(top2 - this.H)) {
                            i3 = 6;
                        } else {
                            i3 = 4;
                        }
                    } else if (Math.abs(top2 - this.E) >= Math.abs(top2 - this.H)) {
                        i3 = 4;
                    }
                } else {
                    if (!this.b) {
                        top = v.getTop();
                        if (Math.abs(top - this.F) < Math.abs(top - this.H)) {
                            i3 = 6;
                        }
                    }
                    i3 = 4;
                }
            } else if (this.Q == 0) {
                top2 = v.getTop();
                if (this.b) {
                    i2 = this.F;
                    if (top2 < i2) {
                        if (top2 >= Math.abs(top2 - this.H)) {
                            if (shouldSkipHalfExpandedStateWhenDragging()) {
                                i3 = 4;
                            } else {
                                i3 = 6;
                            }
                        }
                    } else if (Math.abs(top2 - i2) < Math.abs(top2 - this.H)) {
                        i3 = 6;
                    } else {
                        i3 = 4;
                    }
                } else if (Math.abs(top2 - this.E) >= Math.abs(top2 - this.H)) {
                    i3 = 4;
                }
            } else {
                if (!this.b) {
                    top = v.getTop();
                    if (Math.abs(top - this.F) < Math.abs(top - this.H)) {
                        i3 = 6;
                    }
                }
                i3 = 4;
            }
            l(v, i3, false);
            this.R = false;
        }
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public boolean onTouchEvent(CoordinatorLayout coordinatorLayout, V v, MotionEvent motionEvent) {
        if (!v.isShown()) {
            return false;
        }
        int actionMasked = motionEvent.getActionMasked();
        int i = this.M;
        if (i == 1 && actionMasked == 0) {
            return true;
        }
        ub2 ub2Var = this.O;
        if (ub2Var != null && (this.L || i == 1)) {
            ub2Var.l(motionEvent);
        }
        if (actionMasked == 0) {
            this.b0 = -1;
            this.c0 = -1;
            VelocityTracker velocityTracker = this.Z;
            if (velocityTracker != null) {
                velocityTracker.recycle();
                this.Z = null;
            }
        }
        VelocityTracker velocityTrackerObtain = this.Z;
        if (velocityTrackerObtain == null) {
            velocityTrackerObtain = VelocityTracker.obtain();
            this.Z = velocityTrackerObtain;
        }
        velocityTrackerObtain.addMovement(motionEvent);
        if (this.O != null && ((this.L || this.M == 1) && actionMasked == 2 && !this.P)) {
            float fAbs = Math.abs(this.c0 - motionEvent.getY());
            ub2 ub2Var2 = this.O;
            if (fAbs > ub2Var2.b) {
                ub2Var2.c(motionEvent.getPointerId(motionEvent.getActionIndex()), v);
            }
        }
        return !this.P;
    }

    public final void p(boolean z) {
        View view;
        if (this.W != null) {
            a();
            if (this.M != 4 || (view = (View) this.W.get()) == null) {
                return;
            }
            if (z) {
                setState(4);
            } else {
                view.requestLayout();
            }
        }
    }

    public void removeBottomSheetCallback(BottomSheetCallback bottomSheetCallback) {
        this.Y.remove(bottomSheetCallback);
    }

    @Deprecated
    public void setBottomSheetCallback(BottomSheetCallback bottomSheetCallback) {
        Log.w("BottomSheetBehavior", "BottomSheetBehavior now supports multiple callbacks. `setBottomSheetCallback()` removes all existing callbacks, including ones set internally by library authors, which may result in unintended behavior. This may change in the future. Please use `addBottomSheetCallback()` and `removeBottomSheetCallback()` instead to set your own callbacks.");
        ArrayList arrayList = this.Y;
        arrayList.clear();
        if (bottomSheetCallback != null) {
            arrayList.add(bottomSheetCallback);
        }
    }

    public void setDraggable(boolean z) {
        this.L = z;
    }

    public void setExpandedOffset(int i) {
        if (i < 0) {
            jj1.h("offset must be greater than or equal to 0");
        } else {
            this.D = i;
            n(this.M, true);
        }
    }

    public void setFitToContents(boolean z) {
        if (this.b == z) {
            return;
        }
        this.b = z;
        if (this.W != null) {
            a();
        }
        j((this.b && this.M == 6) ? 3 : this.M);
        n(this.M, true);
        m();
    }

    public void setGestureInsetBottomIgnored(boolean z) {
        this.o = z;
    }

    public void setHalfExpandedRatio(float f) {
        if (f <= qf.HUE_RED || f >= 1.0f) {
            jj1.h("ratio must be a float value between 0 and 1");
            return;
        }
        this.G = f;
        if (this.W != null) {
            this.F = (int) ((1.0f - f) * this.V);
        }
    }

    public void setHideFriction(float f) {
        this.S = f;
    }

    public void setHideable(boolean z) {
        if (this.J != z) {
            this.J = z;
            if (!z && this.M == 5) {
                setState(4);
            }
            m();
        }
    }

    public void setHideableInternal(boolean z) {
        this.J = z;
    }

    public void setMaxHeight(int i) {
        this.m = i;
    }

    public void setMaxWidth(int i) {
        this.l = i;
    }

    public final void setPeekHeight(int i, boolean z) {
        boolean z2 = this.g;
        if (i == -1) {
            if (z2) {
                return;
            } else {
                this.g = true;
            }
        } else {
            if (!z2 && this.f == i) {
                return;
            }
            this.g = false;
            this.f = Math.max(0, i);
        }
        p(z);
    }

    public void setSaveFlags(int i) {
        this.a = i;
    }

    public void setShouldRemoveExpandedCorners(boolean z) {
        if (this.y != z) {
            this.y = z;
            n(getState(), true);
        }
    }

    public void setSignificantVelocityThreshold(int i) {
        this.e = i;
    }

    public void setSkipCollapsed(boolean z) {
        this.K = z;
    }

    public void setState(int i) {
        if (i == 1 || i == 2) {
            throw new IllegalArgumentException(b2.s(new StringBuilder("STATE_"), i == 1 ? "DRAGGING" : "SETTLING", " should not be set externally."));
        }
        if (!this.J && i == 5) {
            Log.w("BottomSheetBehavior", "Cannot set state: " + i);
            return;
        }
        int i2 = (i == 6 && this.b && h(i) <= this.E) ? 3 : i;
        WeakReference weakReference = this.W;
        if (weakReference == null || weakReference.get() == null) {
            j(i);
            return;
        }
        View view = (View) this.W.get();
        z9 z9Var = new z9(this, view, i2);
        ViewParent parent = view.getParent();
        if (parent != null && parent.isLayoutRequested() && ViewCompat.isAttachedToWindow(view)) {
            view.post(z9Var);
        } else {
            z9Var.run();
        }
    }

    public void setUpdateImportantForAccessibilityOnSiblings(boolean z) {
        this.c = z;
    }

    public boolean shouldExpandOnUpwardDrag(long j, float f) {
        return false;
    }

    public boolean shouldSkipHalfExpandedStateWhenDragging() {
        return false;
    }

    public boolean shouldSkipSmoothAnimation() {
        return true;
    }

    @Override // defpackage.fw0
    public void startBackProgress(BackEventCompat backEventCompat) {
        lw0 lw0Var = this.a0;
        if (lw0Var == null) {
            return;
        }
        lw0Var.b = backEventCompat;
    }

    @Override // defpackage.fw0
    public void updateBackProgress(BackEventCompat backEventCompat) {
        lw0 lw0Var = this.a0;
        if (lw0Var == null) {
            return;
        }
        if (lw0Var.b == null) {
            Log.w("MaterialBackHelper", "Must call startBackProgress() before updateBackProgress()");
        }
        BackEventCompat backEventCompat2 = lw0Var.b;
        lw0Var.b = backEventCompat;
        if (backEventCompat2 == null) {
            return;
        }
        lw0Var.f(backEventCompat.getProgress());
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class BottomSheetCallback {
        public abstract void onSlide(View view, float f);

        public abstract void onStateChanged(View view, int i);

        public void a(View view) {
        }
    }

    public void setPeekHeight(int i) {
        setPeekHeight(i, false);
    }

    public BottomSheetBehavior() {
        this.a = 0;
        this.b = true;
        this.c = false;
        this.l = -1;
        this.m = -1;
        this.B = new rg(this);
        this.G = 0.5f;
        this.I = -1.0f;
        this.L = true;
        this.M = 4;
        this.N = 4;
        this.S = 0.1f;
        this.Y = new ArrayList();
        this.c0 = -1;
        this.f0 = new SparseIntArray();
        this.g0 = new og(this);
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public void onNestedScroll(CoordinatorLayout coordinatorLayout, V v, View view, int i, int i2, int i3, int i4, int i5, int[] iArr) {
    }
}
