package com.google.android.material.bottomappbar;

import android.animation.AnimatorSet;
import android.animation.ObjectAnimator;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Paint;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.os.Parcelable;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import androidx.appcompat.widget.ActionMenuView;
import androidx.appcompat.widget.Toolbar;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;
import com.google.android.material.behavior.HideBottomViewOnScrollBehavior;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;
import com.google.android.material.floatingactionbutton.FloatingActionButton;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;
import defpackage.ag1;
import defpackage.b43;
import defpackage.bw0;
import defpackage.di1;
import defpackage.dx0;
import defpackage.e03;
import defpackage.eg;
import defpackage.fg;
import defpackage.gf1;
import defpackage.gg;
import defpackage.ig;
import defpackage.jg;
import defpackage.k7;
import defpackage.kg;
import defpackage.lg;
import defpackage.mg;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.pd2;
import defpackage.qf;
import defpackage.rx0;
import defpackage.uh1;
import defpackage.vd2;
import defpackage.y12;
import java.lang.ref.WeakReference;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BottomAppBar extends Toolbar implements androidx.coordinatorlayout.widget.a {
    public static final int FAB_ALIGNMENT_MODE_CENTER = 0;
    public static final int FAB_ALIGNMENT_MODE_END = 1;
    public static final int FAB_ANCHOR_MODE_CRADLE = 1;
    public static final int FAB_ANCHOR_MODE_EMBED = 0;
    public static final int FAB_ANIMATION_MODE_SCALE = 0;
    public static final int FAB_ANIMATION_MODE_SLIDE = 1;
    public static final int MENU_ALIGNMENT_MODE_AUTO = 0;
    public static final int MENU_ALIGNMENT_MODE_START = 1;
    public static final int v0 = uh1.Widget_MaterialComponents_BottomAppBar;
    public static final int w0 = nf1.motionDurationLong2;
    public static final int x0 = nf1.motionEasingEmphasizedInterpolator;
    public Integer U;
    public final MaterialShapeDrawable V;
    public AnimatorSet W;
    public AnimatorSet a0;
    public int b0;
    public int c0;
    public int d0;
    public final int e0;
    public int f0;
    public int g0;
    public final boolean h0;
    public boolean i0;
    public final boolean j0;
    public final boolean k0;
    public final boolean l0;
    public int m0;
    public boolean n0;
    public boolean o0;
    public Behavior p0;
    public int q0;
    public int r0;
    public int s0;
    public final fg t0;
    public final gg u0;

    /* JADX WARN: Illegal instructions before constructor call */
    public BottomAppBar(Context context, AttributeSet attributeSet, int i) {
        int i2 = v0;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable();
        this.V = materialShapeDrawable;
        this.m0 = 0;
        this.n0 = false;
        this.o0 = true;
        this.t0 = new fg(this, (byte) 0);
        this.u0 = new gg(this);
        Context context2 = getContext();
        TypedArray typedArrayD = y12.d(context2, attributeSet, di1.BottomAppBar, i, i2, new int[0]);
        ColorStateList colorStateListB = nx0.b(context2, typedArrayD, di1.BottomAppBar_backgroundTint);
        int i3 = di1.BottomAppBar_navigationIconTint;
        if (typedArrayD.hasValue(i3)) {
            setNavigationIconTint(typedArrayD.getColor(i3, -1));
        }
        int dimensionPixelSize = typedArrayD.getDimensionPixelSize(di1.BottomAppBar_elevation, 0);
        float dimensionPixelOffset = typedArrayD.getDimensionPixelOffset(di1.BottomAppBar_fabCradleMargin, 0);
        float dimensionPixelOffset2 = typedArrayD.getDimensionPixelOffset(di1.BottomAppBar_fabCradleRoundedCornerRadius, 0);
        float dimensionPixelOffset3 = typedArrayD.getDimensionPixelOffset(di1.BottomAppBar_fabCradleVerticalOffset, 0);
        this.b0 = typedArrayD.getInt(di1.BottomAppBar_fabAlignmentMode, 0);
        this.c0 = typedArrayD.getInt(di1.BottomAppBar_fabAnimationMode, 0);
        this.d0 = typedArrayD.getInt(di1.BottomAppBar_fabAnchorMode, 1);
        this.h0 = typedArrayD.getBoolean(di1.BottomAppBar_removeEmbeddedFabElevation, true);
        this.g0 = typedArrayD.getInt(di1.BottomAppBar_menuAlignmentMode, 0);
        this.i0 = typedArrayD.getBoolean(di1.BottomAppBar_hideOnScroll, false);
        this.j0 = typedArrayD.getBoolean(di1.BottomAppBar_paddingBottomSystemWindowInsets, false);
        this.k0 = typedArrayD.getBoolean(di1.BottomAppBar_paddingLeftSystemWindowInsets, false);
        this.l0 = typedArrayD.getBoolean(di1.BottomAppBar_paddingRightSystemWindowInsets, false);
        this.f0 = typedArrayD.getDimensionPixelOffset(di1.BottomAppBar_fabAlignmentModeEndMargin, -1);
        boolean z = typedArrayD.getBoolean(di1.BottomAppBar_addElevationShadow, true);
        typedArrayD.recycle();
        this.e0 = getResources().getDimensionPixelOffset(ag1.mtrl_bottomappbar_fabOffsetEndMode);
        mg mgVar = new mg();
        mgVar.f = -1.0f;
        mgVar.b = dimensionPixelOffset;
        mgVar.a = dimensionPixelOffset2;
        mgVar.b(dimensionPixelOffset3);
        mgVar.e = qf.HUE_RED;
        materialShapeDrawable.setShapeAppearanceModel(ShapeAppearanceModel.builder().setTopEdge(mgVar).build());
        if (z) {
            materialShapeDrawable.setShadowCompatibilityMode(2);
        } else {
            materialShapeDrawable.setShadowCompatibilityMode(1);
            if (Build.VERSION.SDK_INT >= 28) {
                setOutlineAmbientShadowColor(0);
                setOutlineSpotShadowColor(0);
            }
        }
        materialShapeDrawable.setPaintStyle(Paint.Style.FILL);
        materialShapeDrawable.initializeElevationOverlay(context2);
        setElevation(dimensionPixelSize);
        DrawableCompat.setTintList(materialShapeDrawable, colorStateListB);
        ViewCompat.setBackground(this, materialShapeDrawable);
        gg ggVar = new gg(this);
        TypedArray typedArrayObtainStyledAttributes = getContext().obtainStyledAttributes(attributeSet, di1.Insets, i, i2);
        boolean z2 = typedArrayObtainStyledAttributes.getBoolean(di1.Insets_paddingBottomSystemWindowInsets, false);
        boolean z3 = typedArrayObtainStyledAttributes.getBoolean(di1.Insets_paddingLeftSystemWindowInsets, false);
        boolean z4 = typedArrayObtainStyledAttributes.getBoolean(di1.Insets_paddingRightSystemWindowInsets, false);
        typedArrayObtainStyledAttributes.recycle();
        vd2.b(this, new pd2(z2, z3, z4, ggVar));
    }

    public static void G(BottomAppBar bottomAppBar, View view) {
        CoordinatorLayout.LayoutParams layoutParams = (CoordinatorLayout.LayoutParams) view.getLayoutParams();
        int i = 17;
        layoutParams.anchorGravity = 17;
        int i2 = bottomAppBar.d0;
        if (i2 == 1) {
            i = 49;
            layoutParams.anchorGravity = 49;
        }
        if (i2 == 0) {
            layoutParams.anchorGravity = i | 80;
        }
    }

    private ActionMenuView getActionMenuView() {
        for (int i = 0; i < getChildCount(); i++) {
            View childAt = getChildAt(i);
            if (childAt instanceof ActionMenuView) {
                return (ActionMenuView) childAt;
            }
        }
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public int getBottomInset() {
        return this.q0;
    }

    private int getFabAlignmentAnimationDuration() {
        return bw0.c(getContext(), w0, dx0.DEFAULT_FADE_ANIM_DURATION);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public float getFabTranslationX() {
        return C(this.b0);
    }

    private float getFabTranslationY() {
        if (this.d0 == 1) {
            return -getTopEdgeTreatment().d;
        }
        View viewA = A();
        return viewA != null ? (-((getMeasuredHeight() + getBottomInset()) - viewA.getMeasuredHeight())) / 2 : 0;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public int getLeftInset() {
        return this.s0;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public int getRightInset() {
        return this.r0;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public mg getTopEdgeTreatment() {
        return (mg) this.V.getShapeAppearanceModel().getTopEdge();
    }

    /* JADX INFO: Access modifiers changed from: private */
    public void setActionMenuViewPosition() {
        ActionMenuView actionMenuView = getActionMenuView();
        if (actionMenuView == null || this.a0 != null) {
            return;
        }
        actionMenuView.setAlpha(1.0f);
        if (D()) {
            F(actionMenuView, this.b0, this.o0, false);
        } else {
            F(actionMenuView, 0, false, false);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public void setCutoutStateAndTranslateFab() {
        getTopEdgeTreatment().e = getFabTranslationX();
        this.V.setInterpolation((this.o0 && D() && this.d0 == 1) ? 1.0f : qf.HUE_RED);
        View viewA = A();
        if (viewA != null) {
            viewA.setTranslationY(getFabTranslationY());
            viewA.setTranslationX(getFabTranslationX());
        }
    }

    public final View A() {
        if (!(getParent() instanceof CoordinatorLayout)) {
            return null;
        }
        for (View view : ((CoordinatorLayout) getParent()).getDependents(this)) {
            if ((view instanceof FloatingActionButton) || (view instanceof ExtendedFloatingActionButton)) {
                return view;
            }
        }
        return null;
    }

    public final int B(ActionMenuView actionMenuView, int i, boolean z) {
        int i2 = 0;
        if (this.g0 != 1 && (i != 1 || !z)) {
            return 0;
        }
        boolean zF = vd2.f(this);
        int measuredWidth = zF ? getMeasuredWidth() : 0;
        for (int i3 = 0; i3 < getChildCount(); i3++) {
            View childAt = getChildAt(i3);
            if ((childAt.getLayoutParams() instanceof Toolbar.LayoutParams) && (((Toolbar.LayoutParams) childAt.getLayoutParams()).gravity & 8388615) == 8388611) {
                measuredWidth = zF ? Math.min(measuredWidth, childAt.getLeft()) : Math.max(measuredWidth, childAt.getRight());
            }
        }
        int right = zF ? actionMenuView.getRight() : actionMenuView.getLeft();
        int i4 = zF ? this.r0 : -this.s0;
        if (getNavigationIcon() == null) {
            int dimensionPixelOffset = getResources().getDimensionPixelOffset(ag1.m3_bottomappbar_horizontal_padding);
            if (!zF) {
                dimensionPixelOffset = -dimensionPixelOffset;
            }
            i2 = dimensionPixelOffset;
        }
        return measuredWidth - ((right + i4) + i2);
    }

    public final float C(int i) {
        boolean zF = vd2.f(this);
        if (i != 1) {
            return qf.HUE_RED;
        }
        View viewA = A();
        int i2 = zF ? this.s0 : this.r0;
        return ((getMeasuredWidth() / 2) - ((this.f0 == -1 || viewA == null) ? this.e0 + i2 : ((viewA.getMeasuredWidth() / 2) + this.f0) + i2)) * (zF ? -1 : 1);
    }

    public final boolean D() {
        View viewA = A();
        FloatingActionButton floatingActionButton = viewA instanceof FloatingActionButton ? (FloatingActionButton) viewA : null;
        return floatingActionButton != null && floatingActionButton.i();
    }

    public final void E(int i, boolean z) {
        if (!ViewCompat.isLaidOut(this)) {
            this.n0 = false;
            int i2 = this.m0;
            if (i2 != 0) {
                this.m0 = 0;
                getMenu().clear();
                inflateMenu(i2);
                return;
            }
            return;
        }
        AnimatorSet animatorSet = this.a0;
        if (animatorSet != null) {
            animatorSet.cancel();
        }
        ArrayList arrayList = new ArrayList();
        if (!D()) {
            i = 0;
            z = false;
        }
        ActionMenuView actionMenuView = getActionMenuView();
        byte b = 2;
        if (actionMenuView != null) {
            float fabAlignmentAnimationDuration = getFabAlignmentAnimationDuration();
            ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(actionMenuView, "alpha", 1.0f);
            objectAnimatorOfFloat.setDuration((long) (0.8f * fabAlignmentAnimationDuration));
            if (Math.abs(actionMenuView.getTranslationX() - B(actionMenuView, i, z)) > 1.0f) {
                ObjectAnimator objectAnimatorOfFloat2 = ObjectAnimator.ofFloat(actionMenuView, "alpha", qf.HUE_RED);
                objectAnimatorOfFloat2.setDuration((long) (fabAlignmentAnimationDuration * 0.2f));
                objectAnimatorOfFloat2.addListener(new jg(this, actionMenuView, i, z));
                AnimatorSet animatorSet2 = new AnimatorSet();
                animatorSet2.playSequentially(objectAnimatorOfFloat2, objectAnimatorOfFloat);
                arrayList.add(animatorSet2);
            } else if (actionMenuView.getAlpha() < 1.0f) {
                arrayList.add(objectAnimatorOfFloat);
            }
        }
        AnimatorSet animatorSet3 = new AnimatorSet();
        animatorSet3.playTogether(arrayList);
        this.a0 = animatorSet3;
        animatorSet3.addListener(new fg(this, b));
        this.a0.start();
    }

    public final void F(ActionMenuView actionMenuView, int i, boolean z, boolean z2) {
        kg kgVar = new kg(this, actionMenuView, i, z);
        if (z2) {
            actionMenuView.post(kgVar);
        } else {
            kgVar.run();
        }
    }

    public ColorStateList getBackgroundTint() {
        return this.V.getTintList();
    }

    @Override // androidx.coordinatorlayout.widget.a
    public Behavior getBehavior() {
        Behavior behavior = this.p0;
        if (behavior != null) {
            return behavior;
        }
        Behavior behavior2 = new Behavior();
        this.p0 = behavior2;
        return behavior2;
    }

    public float getCradleVerticalOffset() {
        return getTopEdgeTreatment().d;
    }

    public int getFabAlignmentMode() {
        return this.b0;
    }

    public int getFabAlignmentModeEndMargin() {
        return this.f0;
    }

    public int getFabAnchorMode() {
        return this.d0;
    }

    public int getFabAnimationMode() {
        return this.c0;
    }

    public float getFabCradleMargin() {
        return getTopEdgeTreatment().b;
    }

    public float getFabCradleRoundedCornerRadius() {
        return getTopEdgeTreatment().a;
    }

    public boolean getHideOnScroll() {
        return this.i0;
    }

    public int getMenuAlignmentMode() {
        return this.g0;
    }

    @Override // androidx.appcompat.widget.Toolbar, android.view.ViewGroup, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        e03.x(this, this.V);
        if (getParent() instanceof ViewGroup) {
            ((ViewGroup) getParent()).setClipChildren(false);
        }
    }

    @Override // androidx.appcompat.widget.Toolbar, android.view.ViewGroup, android.view.View
    public final void onLayout(boolean z, int i, int i2, int i3, int i4) {
        super.onLayout(z, i, i2, i3, i4);
        if (z) {
            AnimatorSet animatorSet = this.a0;
            if (animatorSet != null) {
                animatorSet.cancel();
            }
            AnimatorSet animatorSet2 = this.W;
            if (animatorSet2 != null) {
                animatorSet2.cancel();
            }
            setCutoutStateAndTranslateFab();
            View viewA = A();
            if (viewA != null && ViewCompat.isLaidOut(viewA)) {
                viewA.post(new eg(viewA, (byte) 0));
            }
        }
        setActionMenuViewPosition();
    }

    @Override // androidx.appcompat.widget.Toolbar, android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        if (!(parcelable instanceof lg)) {
            super.onRestoreInstanceState(parcelable);
            return;
        }
        lg lgVar = (lg) parcelable;
        super.onRestoreInstanceState(lgVar.a);
        this.b0 = lgVar.b;
        this.o0 = lgVar.c;
    }

    @Override // androidx.appcompat.widget.Toolbar, android.view.View
    public final Parcelable onSaveInstanceState() {
        lg lgVar = new lg(super.onSaveInstanceState());
        lgVar.b = this.b0;
        lgVar.c = this.o0;
        return lgVar;
    }

    public void setBackgroundTint(ColorStateList colorStateList) {
        DrawableCompat.setTintList(this.V, colorStateList);
    }

    public void setCradleVerticalOffset(float f) {
        if (f != getCradleVerticalOffset()) {
            getTopEdgeTreatment().b(f);
            this.V.invalidateSelf();
            setCutoutStateAndTranslateFab();
        }
    }

    @Override // android.view.View
    public void setElevation(float f) {
        MaterialShapeDrawable materialShapeDrawable = this.V;
        materialShapeDrawable.setElevation(f);
        int shadowRadius = materialShapeDrawable.getShadowRadius() - materialShapeDrawable.getShadowOffsetY();
        Behavior behavior = getBehavior();
        behavior.h = shadowRadius;
        if (behavior.g == 1) {
            setTranslationY(behavior.f + shadowRadius);
        }
    }

    public void setFabAlignmentMode(int i) {
        setFabAlignmentModeAndReplaceMenu(i, 0);
    }

    public void setFabAlignmentModeAndReplaceMenu(int i, int i2) {
        this.m0 = i2;
        byte b = 1;
        this.n0 = true;
        E(i, this.o0);
        if (this.b0 != i && ViewCompat.isLaidOut(this)) {
            AnimatorSet animatorSet = this.W;
            if (animatorSet != null) {
                animatorSet.cancel();
            }
            ArrayList arrayList = new ArrayList();
            if (this.c0 == 1) {
                View viewA = A();
                ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(viewA instanceof FloatingActionButton ? (FloatingActionButton) viewA : null, "translationX", C(i));
                objectAnimatorOfFloat.setDuration(getFabAlignmentAnimationDuration());
                arrayList.add(objectAnimatorOfFloat);
            } else {
                View viewA2 = A();
                FloatingActionButton floatingActionButton = viewA2 instanceof FloatingActionButton ? (FloatingActionButton) viewA2 : null;
                if (floatingActionButton != null && !floatingActionButton.h()) {
                    floatingActionButton.g(new ig(this, i), true);
                }
            }
            AnimatorSet animatorSet2 = new AnimatorSet();
            animatorSet2.playTogether(arrayList);
            animatorSet2.setInterpolator(b43.v(getContext(), x0, k7.LINEAR_INTERPOLATOR));
            this.W = animatorSet2;
            animatorSet2.addListener(new fg(this, b));
            this.W.start();
        }
        this.b0 = i;
    }

    public void setFabAlignmentModeEndMargin(int i) {
        if (this.f0 != i) {
            this.f0 = i;
            setCutoutStateAndTranslateFab();
        }
    }

    public void setFabAnchorMode(int i) {
        this.d0 = i;
        setCutoutStateAndTranslateFab();
        View viewA = A();
        if (viewA != null) {
            G(this, viewA);
            viewA.requestLayout();
            this.V.invalidateSelf();
        }
    }

    public void setFabAnimationMode(int i) {
        this.c0 = i;
    }

    public void setFabCornerSize(float f) {
        if (f != getTopEdgeTreatment().f) {
            getTopEdgeTreatment().f = f;
            this.V.invalidateSelf();
        }
    }

    public void setFabCradleMargin(float f) {
        if (f != getFabCradleMargin()) {
            getTopEdgeTreatment().b = f;
            this.V.invalidateSelf();
        }
    }

    public void setFabCradleRoundedCornerRadius(float f) {
        if (f != getFabCradleRoundedCornerRadius()) {
            getTopEdgeTreatment().a = f;
            this.V.invalidateSelf();
        }
    }

    public boolean setFabDiameter(int i) {
        float f = i;
        if (f == getTopEdgeTreatment().c) {
            return false;
        }
        getTopEdgeTreatment().c = f;
        this.V.invalidateSelf();
        return true;
    }

    public void setHideOnScroll(boolean z) {
        this.i0 = z;
    }

    public void setMenuAlignmentMode(int i) {
        if (this.g0 != i) {
            this.g0 = i;
            ActionMenuView actionMenuView = getActionMenuView();
            if (actionMenuView != null) {
                F(actionMenuView, this.b0, D(), false);
            }
        }
    }

    @Override // androidx.appcompat.widget.Toolbar
    public void setNavigationIcon(Drawable drawable) {
        if (drawable != null && this.U != null) {
            drawable = DrawableCompat.wrap(drawable.mutate());
            DrawableCompat.setTint(drawable, this.U.intValue());
        }
        super.setNavigationIcon(drawable);
    }

    public void setNavigationIconTint(int i) {
        this.U = Integer.valueOf(i);
        Drawable navigationIcon = getNavigationIcon();
        if (navigationIcon != null) {
            setNavigationIcon(navigationIcon);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Behavior extends HideBottomViewOnScrollBehavior<BottomAppBar> {
        public final Rect m;
        public WeakReference n;
        public int o;
        public final a p;

        public Behavior() {
            this.p = new a(this);
            this.m = new Rect();
        }

        @Override // com.google.android.material.behavior.HideBottomViewOnScrollBehavior, androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean onLayoutChild(CoordinatorLayout coordinatorLayout, View view, int i) {
            BottomAppBar bottomAppBar = (BottomAppBar) view;
            this.n = new WeakReference(bottomAppBar);
            int i2 = BottomAppBar.v0;
            View viewA = bottomAppBar.A();
            if (viewA != null && !ViewCompat.isLaidOut(viewA)) {
                BottomAppBar.G(bottomAppBar, viewA);
                this.o = ((ViewGroup.MarginLayoutParams) ((CoordinatorLayout.LayoutParams) viewA.getLayoutParams())).bottomMargin;
                if (viewA instanceof FloatingActionButton) {
                    FloatingActionButton floatingActionButton = (FloatingActionButton) viewA;
                    if (bottomAppBar.d0 == 0 && bottomAppBar.h0) {
                        ViewCompat.setElevation(floatingActionButton, qf.HUE_RED);
                        floatingActionButton.setCompatElevation(qf.HUE_RED);
                    }
                    if (floatingActionButton.getShowMotionSpec() == null) {
                        floatingActionButton.setShowMotionSpecResource(gf1.mtrl_fab_show_motion_spec);
                    }
                    if (floatingActionButton.getHideMotionSpec() == null) {
                        floatingActionButton.setHideMotionSpecResource(gf1.mtrl_fab_hide_motion_spec);
                    }
                    floatingActionButton.c(bottomAppBar.t0);
                    floatingActionButton.d(new fg(bottomAppBar, (byte) 3));
                    floatingActionButton.e(bottomAppBar.u0);
                }
                viewA.addOnLayoutChangeListener(this.p);
                bottomAppBar.setCutoutStateAndTranslateFab();
            }
            coordinatorLayout.onLayoutChild(bottomAppBar, i);
            return super.onLayoutChild(coordinatorLayout, bottomAppBar, i);
        }

        @Override // com.google.android.material.behavior.HideBottomViewOnScrollBehavior, androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean onStartNestedScroll(CoordinatorLayout coordinatorLayout, View view, View view2, View view3, int i, int i2) {
            BottomAppBar bottomAppBar = (BottomAppBar) view;
            return bottomAppBar.getHideOnScroll() && super.onStartNestedScroll(coordinatorLayout, bottomAppBar, view2, view3, i, i2);
        }

        public Behavior(Context context, AttributeSet attributeSet) {
            super(context, attributeSet);
            this.p = new a(this);
            this.m = new Rect();
        }
    }

    @Override // androidx.appcompat.widget.Toolbar
    public void setSubtitle(CharSequence charSequence) {
    }

    @Override // androidx.appcompat.widget.Toolbar
    public void setTitle(CharSequence charSequence) {
    }

    public BottomAppBar(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.bottomAppBarStyle);
    }
}
