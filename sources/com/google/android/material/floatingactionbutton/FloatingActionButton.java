package com.google.android.material.floatingactionbutton;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Matrix;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.LayerDrawable;
import android.graphics.drawable.RippleDrawable;
import android.os.Bundle;
import android.os.Parcelable;
import android.util.AttributeSet;
import android.util.Log;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.widget.ImageView;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.content.ContextCompat;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;
import com.google.android.material.appbar.AppBarLayout;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.shape.ShapeAppearanceModel;
import defpackage.ag1;
import defpackage.au1;
import defpackage.be2;
import defpackage.bm1;
import defpackage.d9;
import defpackage.dg;
import defpackage.di1;
import defpackage.e03;
import defpackage.fa0;
import defpackage.fg;
import defpackage.g9;
import defpackage.ga0;
import defpackage.gg;
import defpackage.gv0;
import defpackage.ha0;
import defpackage.hg;
import defpackage.ia3;
import defpackage.ig;
import defpackage.iy;
import defpackage.jj1;
import defpackage.n70;
import defpackage.n80;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.o70;
import defpackage.qf;
import defpackage.qv1;
import defpackage.r70;
import defpackage.rx0;
import defpackage.uf1;
import defpackage.uh1;
import defpackage.vd2;
import defpackage.x11;
import defpackage.y12;
import defpackage.y90;
import defpackage.z8;
import defpackage.z90;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class FloatingActionButton extends be2 implements n70, au1, androidx.coordinatorlayout.widget.a {
    public static final int NO_CUSTOM_SIZE = 0;
    public static final int SIZE_AUTO = -1;
    public static final int SIZE_MINI = 1;
    public static final int SIZE_NORMAL = 0;
    public static final int q = uh1.Widget_Design_FloatingActionButton;
    public ColorStateList b;
    public PorterDuff.Mode c;
    public ColorStateList d;
    public PorterDuff.Mode e;
    public ColorStateList f;
    public int g;
    public int h;
    public int i;
    public int j;
    public boolean k;
    public final Rect l;
    public final Rect m;
    public final d9 n;
    public final o70 o;
    public ha0 p;

    /* JADX WARN: Illegal instructions before constructor call */
    public FloatingActionButton(Context context, AttributeSet attributeSet, int i) {
        Drawable drawable;
        Drawable layerDrawable;
        int i2 = q;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.l = new Rect();
        this.m = new Rect();
        Context context2 = getContext();
        TypedArray typedArrayD = y12.d(context2, attributeSet, di1.FloatingActionButton, i, i2, new int[0]);
        this.b = nx0.b(context2, typedArrayD, di1.FloatingActionButton_backgroundTint);
        this.c = vd2.g(typedArrayD.getInt(di1.FloatingActionButton_backgroundTintMode, -1), null);
        this.f = nx0.b(context2, typedArrayD, di1.FloatingActionButton_rippleColor);
        this.g = typedArrayD.getInt(di1.FloatingActionButton_fabSize, -1);
        this.h = typedArrayD.getDimensionPixelSize(di1.FloatingActionButton_fabCustomSize, 0);
        int dimensionPixelSize = typedArrayD.getDimensionPixelSize(di1.FloatingActionButton_borderWidth, 0);
        float dimension = typedArrayD.getDimension(di1.FloatingActionButton_elevation, qf.HUE_RED);
        float dimension2 = typedArrayD.getDimension(di1.FloatingActionButton_hoveredFocusedTranslationZ, qf.HUE_RED);
        float dimension3 = typedArrayD.getDimension(di1.FloatingActionButton_pressedTranslationZ, qf.HUE_RED);
        this.k = typedArrayD.getBoolean(di1.FloatingActionButton_useCompatPadding, false);
        int dimensionPixelSize2 = getResources().getDimensionPixelSize(ag1.mtrl_fab_min_touch_target);
        setMaxImageSize(typedArrayD.getDimensionPixelSize(di1.FloatingActionButton_maxImageSize, 0));
        x11 x11VarA = x11.a(context2, typedArrayD, di1.FloatingActionButton_showMotionSpec);
        x11 x11VarA2 = x11.a(context2, typedArrayD, di1.FloatingActionButton_hideMotionSpec);
        ShapeAppearanceModel shapeAppearanceModelBuild = ShapeAppearanceModel.builder(context2, attributeSet, i, i2, ShapeAppearanceModel.PILL).build();
        boolean z = typedArrayD.getBoolean(di1.FloatingActionButton_ensureMinTouchTargetSize, false);
        setEnabled(typedArrayD.getBoolean(di1.FloatingActionButton_android_enabled, true));
        typedArrayD.recycle();
        d9 d9Var = new d9(this);
        this.n = d9Var;
        d9Var.b(attributeSet, i);
        this.o = new o70(this);
        getImpl().h(shapeAppearanceModelBuild);
        fa0 impl = getImpl();
        ColorStateList colorStateList = this.b;
        PorterDuff.Mode mode = this.c;
        ColorStateList colorStateList2 = this.f;
        ha0 ha0Var = (ha0) impl;
        FloatingActionButton floatingActionButton = ha0Var.u;
        ShapeAppearanceModel shapeAppearanceModel = ha0Var.a;
        shapeAppearanceModel.getClass();
        ga0 ga0Var = new ga0(shapeAppearanceModel);
        ha0Var.b = ga0Var;
        ga0Var.setTintList(colorStateList);
        if (mode != null) {
            ha0Var.b.setTintMode(mode);
        }
        ha0Var.b.initializeElevationOverlay(floatingActionButton.getContext());
        if (dimensionPixelSize > 0) {
            Context context3 = floatingActionButton.getContext();
            ShapeAppearanceModel shapeAppearanceModel2 = ha0Var.a;
            shapeAppearanceModel2.getClass();
            dg dgVar = new dg(shapeAppearanceModel2);
            int color = ContextCompat.getColor(context3, uf1.design_fab_stroke_top_outer_color);
            int color2 = ContextCompat.getColor(context3, uf1.design_fab_stroke_top_inner_color);
            int color3 = ContextCompat.getColor(context3, uf1.design_fab_stroke_end_inner_color);
            int color4 = ContextCompat.getColor(context3, uf1.design_fab_stroke_end_outer_color);
            dgVar.i = color;
            dgVar.j = color2;
            dgVar.k = color3;
            dgVar.l = color4;
            float f = dimensionPixelSize;
            if (dgVar.h != f) {
                dgVar.h = f;
                dgVar.b.setStrokeWidth(f * 1.3333f);
                dgVar.n = true;
                dgVar.invalidateSelf();
            }
            if (colorStateList != null) {
                dgVar.m = colorStateList.getColorForState(dgVar.getState(), dgVar.m);
            }
            dgVar.p = colorStateList;
            dgVar.n = true;
            dgVar.invalidateSelf();
            ha0Var.d = dgVar;
            dg dgVar2 = ha0Var.d;
            dgVar2.getClass();
            ga0 ga0Var2 = ha0Var.b;
            ga0Var2.getClass();
            layerDrawable = new LayerDrawable(new Drawable[]{dgVar2, ga0Var2});
            drawable = null;
        } else {
            drawable = null;
            ha0Var.d = null;
            layerDrawable = ha0Var.b;
        }
        RippleDrawable rippleDrawable = new RippleDrawable(bm1.c(colorStateList2), layerDrawable, drawable);
        ha0Var.c = rippleDrawable;
        ha0Var.e = rippleDrawable;
        getImpl().k = dimensionPixelSize2;
        fa0 impl2 = getImpl();
        if (impl2.h != dimension) {
            impl2.h = dimension;
            impl2.e(dimension, impl2.i, impl2.j);
        }
        fa0 impl3 = getImpl();
        if (impl3.i != dimension2) {
            impl3.i = dimension2;
            impl3.e(impl3.h, dimension2, impl3.j);
        }
        fa0 impl4 = getImpl();
        if (impl4.j != dimension3) {
            impl4.j = dimension3;
            impl4.e(impl4.h, impl4.i, dimension3);
        }
        getImpl().m = x11VarA;
        getImpl().n = x11VarA2;
        getImpl().f = z;
        setScaleType(ImageView.ScaleType.MATRIX);
    }

    private fa0 getImpl() {
        ha0 ha0Var = this.p;
        if (ha0Var != null) {
            return ha0Var;
        }
        ha0 ha0Var2 = new ha0(this, new gv0((Object) this, (byte) 17));
        this.p = ha0Var2;
        return ha0Var2;
    }

    public final void c(fg fgVar) {
        fa0 impl = getImpl();
        ArrayList arrayList = impl.s;
        if (arrayList == null) {
            arrayList = new ArrayList();
            impl.s = arrayList;
        }
        arrayList.add(fgVar);
    }

    public final void d(fg fgVar) {
        fa0 impl = getImpl();
        ArrayList arrayList = impl.r;
        if (arrayList == null) {
            arrayList = new ArrayList();
            impl.r = arrayList;
        }
        arrayList.add(fgVar);
    }

    @Override // android.widget.ImageView, android.view.View
    public final void drawableStateChanged() {
        super.drawableStateChanged();
        fa0 impl = getImpl();
        getDrawableState();
        impl.getClass();
    }

    public final void e(gg ggVar) {
        fa0 impl = getImpl();
        y90 y90Var = new y90(this, ggVar);
        ArrayList arrayList = impl.t;
        if (arrayList == null) {
            arrayList = new ArrayList();
            impl.t = arrayList;
        }
        arrayList.add(y90Var);
    }

    public final int f(int i) {
        int i2 = this.h;
        if (i2 != 0) {
            return i2;
        }
        Resources resources = getResources();
        if (i != -1) {
            return i != 1 ? resources.getDimensionPixelSize(ag1.design_fab_size_normal) : resources.getDimensionPixelSize(ag1.design_fab_size_mini);
        }
        return Math.max(resources.getConfiguration().screenWidthDp, resources.getConfiguration().screenHeightDp) < 470 ? f(1) : f(0);
    }

    public final void g(ig igVar, boolean z) {
        fa0 impl = getImpl();
        int i = 0;
        g9 g9Var = igVar == null ? null : new g9(this, igVar, (byte) 10, 0 == true ? 1 : 0);
        FloatingActionButton floatingActionButton = impl.u;
        FloatingActionButton floatingActionButton2 = impl.u;
        int visibility = floatingActionButton.getVisibility();
        byte b = impl.q;
        if (visibility == 0) {
            if (b == 1) {
                return;
            }
        } else if (b != 2) {
            return;
        }
        Animator animator = impl.l;
        if (animator != null) {
            animator.cancel();
        }
        if (!ViewCompat.isLaidOut(floatingActionButton2) || floatingActionButton2.isInEditMode()) {
            floatingActionButton2.a(z ? 8 : 4, z);
            if (g9Var != null) {
                ((ia3) g9Var.b).e((FloatingActionButton) g9Var.c);
                return;
            }
            return;
        }
        x11 x11Var = impl.n;
        AnimatorSet animatorSetB = x11Var != null ? impl.b(x11Var, qf.HUE_RED, qf.HUE_RED, qf.HUE_RED) : impl.c(qf.HUE_RED, fa0.D, fa0.E, 0.4f, 0.4f);
        animatorSetB.addListener(new z90(impl, z, g9Var));
        ArrayList arrayList = impl.s;
        if (arrayList != null) {
            int size = arrayList.size();
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                animatorSetB.addListener((Animator.AnimatorListener) obj);
            }
        }
        animatorSetB.start();
    }

    @Override // android.view.View
    public ColorStateList getBackgroundTintList() {
        return this.b;
    }

    @Override // android.view.View
    public PorterDuff.Mode getBackgroundTintMode() {
        return this.c;
    }

    @Override // androidx.coordinatorlayout.widget.a
    public CoordinatorLayout.Behavior<FloatingActionButton> getBehavior() {
        return new Behavior();
    }

    public float getCompatElevation() {
        return ((ha0) getImpl()).u.getElevation();
    }

    public float getCompatHoveredFocusedTranslationZ() {
        return getImpl().i;
    }

    public float getCompatPressedTranslationZ() {
        return getImpl().j;
    }

    public Drawable getContentBackground() {
        return getImpl().e;
    }

    public int getCustomSize() {
        return this.h;
    }

    public int getExpandedComponentIdHint() {
        return this.o.c;
    }

    public x11 getHideMotionSpec() {
        return getImpl().n;
    }

    @Deprecated
    public int getRippleColor() {
        ColorStateList colorStateList = this.f;
        if (colorStateList != null) {
            return colorStateList.getDefaultColor();
        }
        return 0;
    }

    public ColorStateList getRippleColorStateList() {
        return this.f;
    }

    public ShapeAppearanceModel getShapeAppearanceModel() {
        ShapeAppearanceModel shapeAppearanceModel = getImpl().a;
        shapeAppearanceModel.getClass();
        return shapeAppearanceModel;
    }

    public x11 getShowMotionSpec() {
        return getImpl().m;
    }

    public int getSize() {
        return this.g;
    }

    public int getSizeDimension() {
        return f(this.g);
    }

    public ColorStateList getSupportBackgroundTintList() {
        return getBackgroundTintList();
    }

    public PorterDuff.Mode getSupportBackgroundTintMode() {
        return getBackgroundTintMode();
    }

    public ColorStateList getSupportImageTintList() {
        return this.d;
    }

    public PorterDuff.Mode getSupportImageTintMode() {
        return this.e;
    }

    public boolean getUseCompatPadding() {
        return this.k;
    }

    public final boolean h() {
        fa0 impl = getImpl();
        int visibility = impl.u.getVisibility();
        byte b = impl.q;
        if (visibility == 0) {
            if (b != 1) {
                return false;
            }
        } else if (b == 2) {
            return false;
        }
        return true;
    }

    public final boolean i() {
        fa0 impl = getImpl();
        int visibility = impl.u.getVisibility();
        byte b = impl.q;
        if (visibility != 0) {
            if (b != 2) {
                return false;
            }
        } else if (b == 1) {
            return false;
        }
        return true;
    }

    public final void j(Rect rect) {
        int i = rect.left;
        Rect rect2 = this.l;
        rect.left = i + rect2.left;
        rect.top += rect2.top;
        rect.right -= rect2.right;
        rect.bottom -= rect2.bottom;
    }

    @Override // android.widget.ImageView, android.view.View
    public final void jumpDrawablesToCurrentState() {
        super.jumpDrawablesToCurrentState();
        getImpl().getClass();
    }

    public final void k() {
        Drawable drawable = getDrawable();
        if (drawable == null) {
            return;
        }
        ColorStateList colorStateList = this.d;
        if (colorStateList == null) {
            DrawableCompat.clearColorFilter(drawable);
            return;
        }
        int colorForState = colorStateList.getColorForState(getDrawableState(), 0);
        PorterDuff.Mode mode = this.e;
        if (mode == null) {
            mode = PorterDuff.Mode.SRC_IN;
        }
        drawable.mutate().setColorFilter(z8.c(colorForState, mode));
    }

    public final void l(hg hgVar, boolean z) {
        fa0 impl = getImpl();
        int i = 0;
        g9 g9Var = hgVar == null ? null : new g9(this, hgVar, (byte) 10, 0 == true ? 1 : 0);
        FloatingActionButton floatingActionButton = impl.u;
        Matrix matrix = impl.z;
        FloatingActionButton floatingActionButton2 = impl.u;
        int visibility = floatingActionButton.getVisibility();
        byte b = impl.q;
        if (visibility != 0) {
            if (b == 2) {
                return;
            }
        } else if (b != 1) {
            return;
        }
        Animator animator = impl.l;
        if (animator != null) {
            animator.cancel();
        }
        boolean z2 = impl.m == null;
        if (!ViewCompat.isLaidOut(floatingActionButton2) || floatingActionButton2.isInEditMode()) {
            floatingActionButton.a(0, z);
            floatingActionButton.setAlpha(1.0f);
            floatingActionButton.setScaleY(1.0f);
            floatingActionButton.setScaleX(1.0f);
            impl.o = 1.0f;
            impl.a(1.0f, matrix);
            floatingActionButton2.setImageMatrix(matrix);
            if (g9Var != null) {
                ((ia3) g9Var.b).f();
                return;
            }
            return;
        }
        if (floatingActionButton.getVisibility() != 0) {
            float f = qf.HUE_RED;
            floatingActionButton.setAlpha(qf.HUE_RED);
            floatingActionButton.setScaleY(z2 ? 0.4f : 0.0f);
            floatingActionButton.setScaleX(z2 ? 0.4f : 0.0f);
            if (z2) {
                f = 0.4f;
            }
            impl.o = f;
            impl.a(f, matrix);
            floatingActionButton2.setImageMatrix(matrix);
        }
        x11 x11Var = impl.m;
        AnimatorSet animatorSetB = x11Var != null ? impl.b(x11Var, 1.0f, 1.0f, 1.0f) : impl.c(1.0f, fa0.B, fa0.C, 1.0f, 1.0f);
        animatorSetB.addListener(new n80(impl, z, g9Var));
        ArrayList arrayList = impl.r;
        if (arrayList != null) {
            int size = arrayList.size();
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                animatorSetB.addListener((Animator.AnimatorListener) obj);
            }
        }
        animatorSetB.start();
    }

    @Override // android.widget.ImageView, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        fa0 impl = getImpl();
        ga0 ga0Var = impl.b;
        if (ga0Var != null) {
            e03.x(impl.u, ga0Var);
        }
    }

    @Override // android.widget.ImageView, android.view.View
    public final void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        getImpl().u.getViewTreeObserver();
    }

    @Override // android.widget.ImageView, android.view.View
    public final void onMeasure(int i, int i2) {
        int sizeDimension = getSizeDimension();
        this.i = (sizeDimension - this.j) / 2;
        getImpl().i();
        int iMin = Math.min(View.resolveSize(sizeDimension, i), View.resolveSize(sizeDimension, i2));
        Rect rect = this.l;
        setMeasuredDimension(rect.left + iMin + rect.right, iMin + rect.top + rect.bottom);
    }

    @Override // android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        if (!(parcelable instanceof r70)) {
            super.onRestoreInstanceState(parcelable);
            return;
        }
        r70 r70Var = (r70) parcelable;
        super.onRestoreInstanceState(r70Var.a);
        Bundle bundle = (Bundle) r70Var.extendableStates.get("expandableWidgetHelper");
        bundle.getClass();
        o70 o70Var = this.o;
        o70Var.getClass();
        o70Var.b = bundle.getBoolean("expanded", false);
        o70Var.c = bundle.getInt("expandedComponentIdHint", 0);
        if (o70Var.b) {
            FloatingActionButton floatingActionButton = o70Var.a;
            ViewParent parent = floatingActionButton.getParent();
            if (parent instanceof CoordinatorLayout) {
                ((CoordinatorLayout) parent).dispatchDependentViewsChanged(floatingActionButton);
            }
        }
    }

    @Override // android.view.View
    public final Parcelable onSaveInstanceState() {
        Parcelable parcelableOnSaveInstanceState = super.onSaveInstanceState();
        if (parcelableOnSaveInstanceState == null) {
            parcelableOnSaveInstanceState = new Bundle();
        }
        r70 r70Var = new r70(parcelableOnSaveInstanceState);
        qv1 qv1Var = r70Var.extendableStates;
        o70 o70Var = this.o;
        o70Var.getClass();
        Bundle bundle = new Bundle();
        bundle.putBoolean("expanded", o70Var.b);
        bundle.putInt("expandedComponentIdHint", o70Var.c);
        qv1Var.put("expandableWidgetHelper", bundle);
        return r70Var;
    }

    @Override // android.view.View
    public final boolean onTouchEvent(MotionEvent motionEvent) {
        if (motionEvent.getAction() == 0) {
            int measuredWidth = getMeasuredWidth();
            int measuredHeight = getMeasuredHeight();
            Rect rect = this.m;
            rect.set(0, 0, measuredWidth, measuredHeight);
            j(rect);
            ha0 ha0Var = this.p;
            int i = -(ha0Var.f ? Math.max((ha0Var.k - ha0Var.u.getSizeDimension()) / 2, 0) : 0);
            rect.inset(i, i);
            if (!rect.contains((int) motionEvent.getX(), (int) motionEvent.getY())) {
                return false;
            }
        }
        return super.onTouchEvent(motionEvent);
    }

    @Override // android.view.View
    public void setBackgroundColor(int i) {
        Log.i("FloatingActionButton", "Setting a custom background is not supported.");
    }

    @Override // android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        Log.i("FloatingActionButton", "Setting a custom background is not supported.");
    }

    @Override // android.view.View
    public void setBackgroundResource(int i) {
        Log.i("FloatingActionButton", "Setting a custom background is not supported.");
    }

    @Override // android.view.View
    public void setBackgroundTintList(ColorStateList colorStateList) {
        if (this.b != colorStateList) {
            this.b = colorStateList;
            fa0 impl = getImpl();
            ga0 ga0Var = impl.b;
            if (ga0Var != null) {
                ga0Var.setTintList(colorStateList);
            }
            dg dgVar = impl.d;
            if (dgVar != null) {
                if (colorStateList != null) {
                    dgVar.m = colorStateList.getColorForState(dgVar.getState(), dgVar.m);
                }
                dgVar.p = colorStateList;
                dgVar.n = true;
                dgVar.invalidateSelf();
            }
        }
    }

    @Override // android.view.View
    public void setBackgroundTintMode(PorterDuff.Mode mode) {
        if (this.c != mode) {
            this.c = mode;
            ga0 ga0Var = getImpl().b;
            if (ga0Var != null) {
                ga0Var.setTintMode(mode);
            }
        }
    }

    public void setCompatElevation(float f) {
        fa0 impl = getImpl();
        if (impl.h != f) {
            impl.h = f;
            impl.e(f, impl.i, impl.j);
        }
    }

    public void setCompatElevationResource(int i) {
        setCompatElevation(getResources().getDimension(i));
    }

    public void setCompatHoveredFocusedTranslationZ(float f) {
        fa0 impl = getImpl();
        if (impl.i != f) {
            impl.i = f;
            impl.e(impl.h, f, impl.j);
        }
    }

    public void setCompatHoveredFocusedTranslationZResource(int i) {
        setCompatHoveredFocusedTranslationZ(getResources().getDimension(i));
    }

    public void setCompatPressedTranslationZ(float f) {
        fa0 impl = getImpl();
        if (impl.j != f) {
            impl.j = f;
            impl.e(impl.h, impl.i, f);
        }
    }

    public void setCompatPressedTranslationZResource(int i) {
        setCompatPressedTranslationZ(getResources().getDimension(i));
    }

    public void setCustomSize(int i) {
        if (i < 0) {
            jj1.h("Custom size must be non-negative");
        } else if (i != this.h) {
            this.h = i;
            requestLayout();
        }
    }

    @Override // android.view.View
    public void setElevation(float f) {
        super.setElevation(f);
        ga0 ga0Var = getImpl().b;
        if (ga0Var != null) {
            ga0Var.setElevation(f);
        }
    }

    public void setEnsureMinTouchTargetSize(boolean z) {
        if (z != getImpl().f) {
            getImpl().f = z;
            requestLayout();
        }
    }

    public boolean setExpanded(boolean z) {
        o70 o70Var = this.o;
        if (o70Var.b == z) {
            return false;
        }
        o70Var.b = z;
        FloatingActionButton floatingActionButton = o70Var.a;
        ViewParent parent = floatingActionButton.getParent();
        if (!(parent instanceof CoordinatorLayout)) {
            return true;
        }
        ((CoordinatorLayout) parent).dispatchDependentViewsChanged(floatingActionButton);
        return true;
    }

    public void setExpandedComponentIdHint(int i) {
        this.o.c = i;
    }

    public void setHideMotionSpec(x11 x11Var) {
        getImpl().n = x11Var;
    }

    public void setHideMotionSpecResource(int i) {
        setHideMotionSpec(x11.b(getContext(), i));
    }

    @Override // android.widget.ImageView
    public void setImageDrawable(Drawable drawable) {
        if (getDrawable() != drawable) {
            super.setImageDrawable(drawable);
            fa0 impl = getImpl();
            float f = impl.o;
            impl.o = f;
            Matrix matrix = impl.z;
            impl.a(f, matrix);
            impl.u.setImageMatrix(matrix);
            if (this.d != null) {
                k();
            }
        }
    }

    @Override // android.widget.ImageView
    public void setImageResource(int i) {
        this.n.c(i);
        k();
    }

    public void setMaxImageSize(int i) {
        this.j = i;
        fa0 impl = getImpl();
        if (impl.p != i) {
            impl.p = i;
            float f = impl.o;
            impl.o = f;
            Matrix matrix = impl.z;
            impl.a(f, matrix);
            impl.u.setImageMatrix(matrix);
        }
    }

    public void setRippleColor(ColorStateList colorStateList) {
        if (this.f != colorStateList) {
            this.f = colorStateList;
            fa0 impl = getImpl();
            ColorStateList colorStateList2 = this.f;
            RippleDrawable rippleDrawable = ((ha0) impl).c;
            if (rippleDrawable != null) {
                rippleDrawable.setColor(bm1.c(colorStateList2));
            } else if (rippleDrawable != null) {
                DrawableCompat.setTintList(rippleDrawable, bm1.c(colorStateList2));
            }
        }
    }

    @Override // android.view.View
    public void setScaleX(float f) {
        super.setScaleX(f);
        getImpl().f();
    }

    @Override // android.view.View
    public void setScaleY(float f) {
        super.setScaleY(f);
        getImpl().f();
    }

    public void setShadowPaddingEnabled(boolean z) {
        fa0 impl = getImpl();
        impl.g = z;
        impl.i();
    }

    @Override // defpackage.au1
    public void setShapeAppearanceModel(ShapeAppearanceModel shapeAppearanceModel) {
        getImpl().h(shapeAppearanceModel);
    }

    public void setShowMotionSpec(x11 x11Var) {
        getImpl().m = x11Var;
    }

    public void setShowMotionSpecResource(int i) {
        setShowMotionSpec(x11.b(getContext(), i));
    }

    public void setSize(int i) {
        this.h = 0;
        if (i != this.g) {
            this.g = i;
            requestLayout();
        }
    }

    public void setSupportBackgroundTintList(ColorStateList colorStateList) {
        setBackgroundTintList(colorStateList);
    }

    public void setSupportBackgroundTintMode(PorterDuff.Mode mode) {
        setBackgroundTintMode(mode);
    }

    public void setSupportImageTintList(ColorStateList colorStateList) {
        if (this.d != colorStateList) {
            this.d = colorStateList;
            k();
        }
    }

    public void setSupportImageTintMode(PorterDuff.Mode mode) {
        if (this.e != mode) {
            this.e = mode;
            k();
        }
    }

    @Override // android.view.View
    public void setTranslationX(float f) {
        super.setTranslationX(f);
        getImpl().g();
    }

    @Override // android.view.View
    public void setTranslationY(float f) {
        super.setTranslationY(f);
        getImpl().g();
    }

    @Override // android.view.View
    public void setTranslationZ(float f) {
        super.setTranslationZ(f);
        getImpl().g();
    }

    public void setUseCompatPadding(boolean z) {
        if (this.k != z) {
            this.k = z;
            ((ha0) getImpl()).i();
        }
    }

    @Override // defpackage.be2, android.widget.ImageView, android.view.View
    public void setVisibility(int i) {
        super.setVisibility(i);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Behavior extends BaseBehavior<FloatingActionButton> {
        public Behavior() {
        }

        public Behavior(Context context, AttributeSet attributeSet) {
            super(context, attributeSet);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class BaseBehavior<T extends FloatingActionButton> extends CoordinatorLayout.Behavior<T> {
        public Rect a;
        public final boolean b;

        public BaseBehavior(Context context, AttributeSet attributeSet) {
            super(context, attributeSet);
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, di1.FloatingActionButton_Behavior_Layout);
            this.b = typedArrayObtainStyledAttributes.getBoolean(di1.FloatingActionButton_Behavior_Layout_behavior_autoHide, true);
            typedArrayObtainStyledAttributes.recycle();
        }

        public final boolean a(CoordinatorLayout coordinatorLayout, AppBarLayout appBarLayout, FloatingActionButton floatingActionButton) {
            CoordinatorLayout.LayoutParams layoutParams = (CoordinatorLayout.LayoutParams) floatingActionButton.getLayoutParams();
            if (!this.b || layoutParams.getAnchorId() != appBarLayout.getId() || floatingActionButton.getUserSetVisibility() != 0) {
                return false;
            }
            Rect rect = this.a;
            if (rect == null) {
                rect = new Rect();
                this.a = rect;
            }
            iy.a(coordinatorLayout, appBarLayout, rect);
            if (rect.bottom <= appBarLayout.getMinimumHeightForVisibleOverlappingContent()) {
                floatingActionButton.g(null, false);
                return true;
            }
            floatingActionButton.l(null, false);
            return true;
        }

        public final boolean b(View view, FloatingActionButton floatingActionButton) {
            CoordinatorLayout.LayoutParams layoutParams = (CoordinatorLayout.LayoutParams) floatingActionButton.getLayoutParams();
            if (!this.b || layoutParams.getAnchorId() != view.getId() || floatingActionButton.getUserSetVisibility() != 0) {
                return false;
            }
            if (view.getTop() < (floatingActionButton.getHeight() / 2) + ((ViewGroup.MarginLayoutParams) ((CoordinatorLayout.LayoutParams) floatingActionButton.getLayoutParams())).topMargin) {
                floatingActionButton.g(null, false);
                return true;
            }
            floatingActionButton.l(null, false);
            return true;
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean getInsetDodgeRect(CoordinatorLayout coordinatorLayout, View view, Rect rect) {
            FloatingActionButton floatingActionButton = (FloatingActionButton) view;
            Rect rect2 = floatingActionButton.l;
            rect.set(floatingActionButton.getLeft() + rect2.left, floatingActionButton.getTop() + rect2.top, floatingActionButton.getRight() - rect2.right, floatingActionButton.getBottom() - rect2.bottom);
            return true;
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final void onAttachedToLayoutParams(CoordinatorLayout.LayoutParams layoutParams) {
            if (layoutParams.dodgeInsetEdges == 0) {
                layoutParams.dodgeInsetEdges = 80;
            }
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean onDependentViewChanged(CoordinatorLayout coordinatorLayout, View view, View view2) {
            FloatingActionButton floatingActionButton = (FloatingActionButton) view;
            if (view2 instanceof AppBarLayout) {
                a(coordinatorLayout, (AppBarLayout) view2, floatingActionButton);
            } else {
                ViewGroup.LayoutParams layoutParams = view2.getLayoutParams();
                if (layoutParams instanceof CoordinatorLayout.LayoutParams ? ((CoordinatorLayout.LayoutParams) layoutParams).getBehavior() instanceof BottomSheetBehavior : false) {
                    b(view2, floatingActionButton);
                }
            }
            return false;
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean onLayoutChild(CoordinatorLayout coordinatorLayout, View view, int i) {
            FloatingActionButton floatingActionButton = (FloatingActionButton) view;
            List<View> dependencies = coordinatorLayout.getDependencies(floatingActionButton);
            int size = dependencies.size();
            int i2 = 0;
            for (int i3 = 0; i3 < size; i3++) {
                View view2 = dependencies.get(i3);
                if (!(view2 instanceof AppBarLayout)) {
                    ViewGroup.LayoutParams layoutParams = view2.getLayoutParams();
                    if ((layoutParams instanceof CoordinatorLayout.LayoutParams ? ((CoordinatorLayout.LayoutParams) layoutParams).getBehavior() instanceof BottomSheetBehavior : false) && b(view2, floatingActionButton)) {
                        break;
                    }
                } else {
                    if (a(coordinatorLayout, (AppBarLayout) view2, floatingActionButton)) {
                        break;
                    }
                }
            }
            coordinatorLayout.onLayoutChild(floatingActionButton, i);
            Rect rect = floatingActionButton.l;
            if (rect != null && rect.centerX() > 0 && rect.centerY() > 0) {
                CoordinatorLayout.LayoutParams layoutParams2 = (CoordinatorLayout.LayoutParams) floatingActionButton.getLayoutParams();
                int i4 = floatingActionButton.getRight() >= coordinatorLayout.getWidth() - ((ViewGroup.MarginLayoutParams) layoutParams2).rightMargin ? rect.right : floatingActionButton.getLeft() <= ((ViewGroup.MarginLayoutParams) layoutParams2).leftMargin ? -rect.left : 0;
                if (floatingActionButton.getBottom() >= coordinatorLayout.getHeight() - ((ViewGroup.MarginLayoutParams) layoutParams2).bottomMargin) {
                    i2 = rect.bottom;
                } else if (floatingActionButton.getTop() <= ((ViewGroup.MarginLayoutParams) layoutParams2).topMargin) {
                    i2 = -rect.top;
                }
                if (i2 != 0) {
                    ViewCompat.offsetTopAndBottom(floatingActionButton, i2);
                }
                if (i4 != 0) {
                    ViewCompat.offsetLeftAndRight(floatingActionButton, i4);
                }
            }
            return true;
        }

        public BaseBehavior() {
            this.b = true;
        }
    }

    public void setRippleColor(int i) {
        setRippleColor(ColorStateList.valueOf(i));
    }

    public FloatingActionButton(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.floatingActionButtonStyle);
    }
}
