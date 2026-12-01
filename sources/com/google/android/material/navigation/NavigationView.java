package com.google.android.material.navigation;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.Path;
import android.graphics.RectF;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.InsetDrawable;
import android.graphics.drawable.RippleDrawable;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import android.util.AttributeSet;
import android.util.Log;
import android.util.Pair;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.Menu;
import android.view.MenuInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.widget.FrameLayout;
import androidx.activity.BackEventCompat;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.core.content.ContextCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.drawerlayout.widget.DrawerLayout;
import com.google.android.material.internal.NavigationMenuView;
import com.google.android.material.internal.ScrimInsetsFrameLayout;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;
import defpackage.a32;
import defpackage.a51;
import defpackage.ag1;
import defpackage.b10;
import defpackage.bm1;
import defpackage.bu1;
import defpackage.c10;
import defpackage.cu1;
import defpackage.d10;
import defpackage.d51;
import defpackage.di1;
import defpackage.du1;
import defpackage.e03;
import defpackage.fw0;
import defpackage.jj1;
import defpackage.jw0;
import defpackage.k7;
import defpackage.l51;
import defpackage.m9;
import defpackage.my1;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.of1;
import defpackage.px0;
import defpackage.qf;
import defpackage.rx0;
import defpackage.rz1;
import defpackage.u00;
import defpackage.uh1;
import defpackage.w51;
import defpackage.x51;
import defpackage.y12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class NavigationView extends ScrimInsetsFrameLayout implements fw0 {
    public static final int[] x = {R.attr.state_checked};
    public static final int[] y = {-16842910};
    public static final int z = uh1.Widget_Design_NavigationView;
    public final a51 h;
    public final l51 i;
    public OnNavigationItemSelectedListener j;
    public final int k;
    public final int[] l;
    public rz1 m;
    public m9 n;
    public boolean o;
    public boolean p;
    public int q;
    public final boolean r;
    public final int s;
    public final bu1 t;
    public final px0 u;
    public final jw0 v;
    public final w51 w;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnNavigationItemSelectedListener {
        boolean onNavigationItemSelected(MenuItem menuItem);
    }

    /* JADX WARN: Code duplicated, block: B:62:0x018a A[PHI: r15
  0x018a: PHI (r15v4 android.graphics.drawable.Drawable) = 
  (r15v3 android.graphics.drawable.Drawable)
  (r15v7 android.graphics.drawable.Drawable)
  (r15v3 android.graphics.drawable.Drawable)
 binds: [B:54:0x014c, B:60:0x0172, B:58:0x015c] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Illegal instructions before constructor call */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r3v3 */
    /* JADX WARN: Type inference failed for: r3v4, types: [boolean, int] */
    /* JADX WARN: Type inference failed for: r3v6 */
    public NavigationView(Context context, AttributeSet attributeSet, int i) {
        ?? r3;
        int i2 = z;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        l51 l51Var = new l51();
        this.i = l51Var;
        this.l = new int[2];
        this.o = true;
        this.p = true;
        this.q = 0;
        this.t = Build.VERSION.SDK_INT >= 33 ? new du1(this) : new cu1(this);
        this.u = new px0(this);
        this.v = new jw0(this, this);
        this.w = new w51(this);
        Context context2 = getContext();
        a51 a51Var = new a51(context2);
        this.h = a51Var;
        a32 a32VarE = y12.e(context2, attributeSet, di1.NavigationView, i, i2, new int[0]);
        TypedArray typedArray = a32VarE.b;
        int i3 = di1.NavigationView_android_background;
        if (typedArray.hasValue(i3)) {
            ViewCompat.setBackground(this, a32VarE.b(i3));
        }
        int dimensionPixelSize = typedArray.getDimensionPixelSize(di1.NavigationView_drawerLayoutCornerSize, 0);
        this.q = dimensionPixelSize;
        this.r = dimensionPixelSize == 0;
        this.s = getResources().getDimensionPixelSize(ag1.m3_navigation_drawer_layout_corner_size);
        Drawable background = getBackground();
        ColorStateList colorStateListD = u00.d(background);
        if (background == null || colorStateListD != null) {
            MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable(ShapeAppearanceModel.builder(context2, attributeSet, i, i2).build());
            if (colorStateListD != null) {
                materialShapeDrawable.setFillColor(colorStateListD);
            }
            materialShapeDrawable.initializeElevationOverlay(context2);
            ViewCompat.setBackground(this, materialShapeDrawable);
        }
        int i4 = di1.NavigationView_elevation;
        if (typedArray.hasValue(i4)) {
            setElevation(typedArray.getDimensionPixelSize(i4, 0));
        }
        setFitsSystemWindows(typedArray.getBoolean(di1.NavigationView_android_fitsSystemWindows, false));
        this.k = typedArray.getDimensionPixelSize(di1.NavigationView_android_maxWidth, 0);
        int i5 = di1.NavigationView_subheaderColor;
        ColorStateList colorStateListA = typedArray.hasValue(i5) ? a32VarE.a(i5) : null;
        int i6 = di1.NavigationView_subheaderTextAppearance;
        int resourceId = typedArray.hasValue(i6) ? typedArray.getResourceId(i6, 0) : 0;
        if (resourceId == 0 && colorStateListA == null) {
            colorStateListA = a(R.attr.textColorSecondary);
        }
        int i7 = di1.NavigationView_itemIconTint;
        ColorStateList colorStateListA2 = typedArray.hasValue(i7) ? a32VarE.a(i7) : a(R.attr.textColorSecondary);
        int i8 = di1.NavigationView_itemTextAppearance;
        int resourceId2 = typedArray.hasValue(i8) ? typedArray.getResourceId(i8, 0) : 0;
        boolean z2 = typedArray.getBoolean(di1.NavigationView_itemTextAppearanceActiveBoldEnabled, true);
        int i9 = di1.NavigationView_itemIconSize;
        if (typedArray.hasValue(i9)) {
            setItemIconSize(typedArray.getDimensionPixelSize(i9, 0));
        }
        int i10 = di1.NavigationView_itemTextColor;
        ColorStateList colorStateListA3 = typedArray.hasValue(i10) ? a32VarE.a(i10) : null;
        if (resourceId2 == 0 && colorStateListA3 == null) {
            colorStateListA3 = a(R.attr.textColorPrimary);
        }
        Drawable drawableB = a32VarE.b(di1.NavigationView_itemBackground);
        if (drawableB == null && (typedArray.hasValue(di1.NavigationView_itemShapeAppearance) || typedArray.hasValue(di1.NavigationView_itemShapeAppearanceOverlay))) {
            drawableB = b(a32VarE, nx0.a(getContext(), a32VarE, di1.NavigationView_itemShapeFillColor));
            ColorStateList colorStateListA4 = nx0.a(context2, a32VarE, di1.NavigationView_itemRippleColor);
            if (colorStateListA4 != null) {
                l51Var.o = new RippleDrawable(bm1.c(colorStateListA4), null, b(a32VarE, null));
                r3 = 0;
                l51Var.updateMenuView(false);
            } else {
                r3 = 0;
            }
        } else {
            r3 = 0;
        }
        int i11 = di1.NavigationView_itemHorizontalPadding;
        if (typedArray.hasValue(i11)) {
            setItemHorizontalPadding(typedArray.getDimensionPixelSize(i11, r3));
        }
        int i12 = di1.NavigationView_itemVerticalPadding;
        if (typedArray.hasValue(i12)) {
            setItemVerticalPadding(typedArray.getDimensionPixelSize(i12, r3));
        }
        setDividerInsetStart(typedArray.getDimensionPixelSize(di1.NavigationView_dividerInsetStart, r3));
        setDividerInsetEnd(typedArray.getDimensionPixelSize(di1.NavigationView_dividerInsetEnd, r3));
        setSubheaderInsetStart(typedArray.getDimensionPixelSize(di1.NavigationView_subheaderInsetStart, r3));
        setSubheaderInsetEnd(typedArray.getDimensionPixelSize(di1.NavigationView_subheaderInsetEnd, r3));
        setTopInsetScrimEnabled(typedArray.getBoolean(di1.NavigationView_topInsetScrimEnabled, this.o));
        setBottomInsetScrimEnabled(typedArray.getBoolean(di1.NavigationView_bottomInsetScrimEnabled, this.p));
        int dimensionPixelSize2 = typedArray.getDimensionPixelSize(di1.NavigationView_itemIconPadding, r3);
        setItemMaxLines(typedArray.getInt(di1.NavigationView_itemMaxLines, 1));
        a51Var.setCallback(new b(this));
        l51Var.e = true;
        l51Var.initForMenu(context2, a51Var);
        if (resourceId != 0) {
            l51Var.h = resourceId;
            l51Var.updateMenuView(r3);
        }
        l51Var.i = colorStateListA;
        l51Var.updateMenuView(r3);
        l51Var.m = colorStateListA2;
        l51Var.updateMenuView(r3);
        int overScrollMode = getOverScrollMode();
        l51Var.C = overScrollMode;
        NavigationMenuView navigationMenuView = l51Var.a;
        if (navigationMenuView != null) {
            navigationMenuView.setOverScrollMode(overScrollMode);
        }
        if (resourceId2 != 0) {
            l51Var.j = resourceId2;
            l51Var.updateMenuView(r3);
        }
        l51Var.k = z2;
        l51Var.updateMenuView(r3);
        l51Var.l = colorStateListA3;
        l51Var.updateMenuView(r3);
        l51Var.n = drawableB;
        l51Var.updateMenuView(r3);
        l51Var.r = dimensionPixelSize2;
        l51Var.updateMenuView(r3);
        a51Var.addMenuPresenter(l51Var);
        addView((View) l51Var.getMenuView(this));
        int i13 = di1.NavigationView_menu;
        if (typedArray.hasValue(i13)) {
            inflateMenu(typedArray.getResourceId(i13, r3));
        }
        int i14 = di1.NavigationView_headerLayout;
        if (typedArray.hasValue(i14)) {
            inflateHeaderView(typedArray.getResourceId(i14, r3));
        }
        a32VarE.g();
        setupInsetScrimsListener();
    }

    private MenuInflater getMenuInflater() {
        rz1 rz1Var = this.m;
        if (rz1Var != null) {
            return rz1Var;
        }
        rz1 rz1Var2 = new rz1(getContext());
        this.m = rz1Var2;
        return rz1Var2;
    }

    private void setupInsetScrimsListener() {
        this.n = new m9(this, (byte) 3);
        getViewTreeObserver().addOnGlobalLayoutListener(this.n);
    }

    public final ColorStateList a(int i) {
        TypedValue typedValue = new TypedValue();
        if (!getContext().getTheme().resolveAttribute(i, typedValue, true)) {
            return null;
        }
        ColorStateList colorStateList = AppCompatResources.getColorStateList(getContext(), typedValue.resourceId);
        if (!getContext().getTheme().resolveAttribute(of1.colorPrimary, typedValue, true)) {
            return null;
        }
        int i2 = typedValue.data;
        int defaultColor = colorStateList.getDefaultColor();
        int[] iArr = y;
        return new ColorStateList(new int[][]{iArr, x, FrameLayout.EMPTY_STATE_SET}, new int[]{colorStateList.getColorForState(iArr, defaultColor), i2, defaultColor});
    }

    public void addHeaderView(View view) {
        l51 l51Var = this.i;
        l51Var.b.addView(view);
        NavigationMenuView navigationMenuView = l51Var.a;
        navigationMenuView.setPadding(0, 0, 0, navigationMenuView.getPaddingBottom());
    }

    public final InsetDrawable b(a32 a32Var, ColorStateList colorStateList) {
        int i = di1.NavigationView_itemShapeAppearance;
        TypedArray typedArray = a32Var.b;
        MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable(ShapeAppearanceModel.builder(getContext(), typedArray.getResourceId(i, 0), typedArray.getResourceId(di1.NavigationView_itemShapeAppearanceOverlay, 0)).build());
        materialShapeDrawable.setFillColor(colorStateList);
        return new InsetDrawable((Drawable) materialShapeDrawable, typedArray.getDimensionPixelSize(di1.NavigationView_itemShapeInsetStart, 0), typedArray.getDimensionPixelSize(di1.NavigationView_itemShapeInsetTop, 0), typedArray.getDimensionPixelSize(di1.NavigationView_itemShapeInsetEnd, 0), typedArray.getDimensionPixelSize(di1.NavigationView_itemShapeInsetBottom, 0));
    }

    public final void c(int i, int i2) {
        if ((getParent() instanceof DrawerLayout) && (getLayoutParams() instanceof DrawerLayout.LayoutParams)) {
            if ((this.q > 0 || this.r) && (getBackground() instanceof MaterialShapeDrawable)) {
                boolean z2 = Gravity.getAbsoluteGravity(((DrawerLayout.LayoutParams) getLayoutParams()).gravity, ViewCompat.getLayoutDirection(this)) == 3;
                MaterialShapeDrawable materialShapeDrawable = (MaterialShapeDrawable) getBackground();
                ShapeAppearanceModel.Builder allCornerSizes = materialShapeDrawable.getShapeAppearanceModel().toBuilder().setAllCornerSizes(this.q);
                if (z2) {
                    allCornerSizes.setTopLeftCornerSize(qf.HUE_RED);
                    allCornerSizes.setBottomLeftCornerSize(qf.HUE_RED);
                } else {
                    allCornerSizes.setTopRightCornerSize(qf.HUE_RED);
                    allCornerSizes.setBottomRightCornerSize(qf.HUE_RED);
                }
                ShapeAppearanceModel shapeAppearanceModelBuild = allCornerSizes.build();
                materialShapeDrawable.setShapeAppearanceModel(shapeAppearanceModelBuild);
                bu1 bu1Var = this.t;
                bu1Var.c = shapeAppearanceModelBuild;
                bu1Var.c();
                bu1Var.a(this);
                bu1Var.d = new RectF(qf.HUE_RED, qf.HUE_RED, i, i2);
                bu1Var.c();
                bu1Var.a(this);
                bu1Var.b = true;
                bu1Var.a(this);
            }
        }
    }

    @Override // defpackage.fw0
    public void cancelBackProgress() {
        d();
        this.u.b();
        if (!this.r || this.q == 0) {
            return;
        }
        this.q = 0;
        c(getWidth(), getHeight());
    }

    public final Pair d() {
        ViewParent parent = getParent();
        ViewGroup.LayoutParams layoutParams = getLayoutParams();
        if ((parent instanceof DrawerLayout) && (layoutParams instanceof DrawerLayout.LayoutParams)) {
            return new Pair((DrawerLayout) parent, (DrawerLayout.LayoutParams) layoutParams);
        }
        my1.k("NavigationView back progress requires the direct parent view to be a DrawerLayout.");
        return null;
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void dispatchDraw(Canvas canvas) {
        bu1 bu1Var = this.t;
        Path path = bu1Var.e;
        if (!bu1Var.b() || path.isEmpty()) {
            super.dispatchDraw(canvas);
            return;
        }
        canvas.save();
        canvas.clipPath(path);
        super.dispatchDraw(canvas);
        canvas.restore();
    }

    public px0 getBackHelper() {
        return this.u;
    }

    public MenuItem getCheckedItem() {
        return this.i.f.b;
    }

    public int getDividerInsetEnd() {
        return this.i.u;
    }

    public int getDividerInsetStart() {
        return this.i.t;
    }

    public int getHeaderCount() {
        return this.i.b.getChildCount();
    }

    public View getHeaderView(int i) {
        return this.i.b.getChildAt(i);
    }

    public Drawable getItemBackground() {
        return this.i.n;
    }

    public int getItemHorizontalPadding() {
        return this.i.p;
    }

    public int getItemIconPadding() {
        return this.i.r;
    }

    public ColorStateList getItemIconTintList() {
        return this.i.m;
    }

    public int getItemMaxLines() {
        return this.i.z;
    }

    public ColorStateList getItemTextColor() {
        return this.i.l;
    }

    public int getItemVerticalPadding() {
        return this.i.q;
    }

    public Menu getMenu() {
        return this.h;
    }

    public int getSubheaderInsetEnd() {
        return this.i.w;
    }

    public int getSubheaderInsetStart() {
        return this.i.v;
    }

    @Override // defpackage.fw0
    public void handleBackInvoked() {
        Pair pairD = d();
        DrawerLayout drawerLayout = (DrawerLayout) pairD.first;
        px0 px0Var = this.u;
        BackEventCompat backEventCompat = px0Var.b;
        px0Var.b = null;
        if (backEventCompat == null || Build.VERSION.SDK_INT < 34) {
            drawerLayout.closeDrawer(this);
            return;
        }
        int i = ((DrawerLayout.LayoutParams) pairD.second).gravity;
        int i2 = d10.a;
        px0Var.c(backEventCompat, i, new c10(drawerLayout, this, (byte) 0), new b10(drawerLayout, (byte) 0));
    }

    public View inflateHeaderView(int i) {
        l51 l51Var = this.i;
        View viewInflate = l51Var.g.inflate(i, (ViewGroup) l51Var.b, false);
        l51Var.b.addView(viewInflate);
        NavigationMenuView navigationMenuView = l51Var.a;
        navigationMenuView.setPadding(0, 0, 0, navigationMenuView.getPaddingBottom());
        return viewInflate;
    }

    public void inflateMenu(int i) {
        l51 l51Var = this.i;
        d51 d51Var = l51Var.f;
        if (d51Var != null) {
            d51Var.c = true;
        }
        getMenuInflater().inflate(i, this.h);
        d51 d51Var2 = l51Var.f;
        if (d51Var2 != null) {
            d51Var2.c = false;
        }
        l51Var.updateMenuView(false);
    }

    public boolean isBottomInsetScrimEnabled() {
        return this.p;
    }

    public boolean isTopInsetScrimEnabled() {
        return this.o;
    }

    @Override // com.google.android.material.internal.ScrimInsetsFrameLayout, android.view.ViewGroup, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        e03.y(this);
        ViewParent parent = getParent();
        if (parent instanceof DrawerLayout) {
            jw0 jw0Var = this.v;
            if (jw0Var.a != null) {
                DrawerLayout drawerLayout = (DrawerLayout) parent;
                w51 w51Var = this.w;
                drawerLayout.removeDrawerListener(w51Var);
                drawerLayout.addDrawerListener(w51Var);
                if (drawerLayout.isDrawerOpen(this)) {
                    jw0Var.a(true);
                }
            }
        }
    }

    @Override // com.google.android.material.internal.ScrimInsetsFrameLayout, android.view.ViewGroup, android.view.View
    public final void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        getViewTreeObserver().removeOnGlobalLayoutListener(this.n);
        ViewParent parent = getParent();
        if (parent instanceof DrawerLayout) {
            ((DrawerLayout) parent).removeDrawerListener(this.w);
        }
    }

    @Override // com.google.android.material.internal.ScrimInsetsFrameLayout
    public final void onInsetsChanged(WindowInsetsCompat windowInsetsCompat) {
        l51 l51Var = this.i;
        l51Var.getClass();
        int systemWindowInsetTop = windowInsetsCompat.getSystemWindowInsetTop();
        if (l51Var.A != systemWindowInsetTop) {
            l51Var.A = systemWindowInsetTop;
            int i = (l51Var.b.getChildCount() <= 0 && l51Var.y) ? l51Var.A : 0;
            NavigationMenuView navigationMenuView = l51Var.a;
            navigationMenuView.setPadding(0, i, 0, navigationMenuView.getPaddingBottom());
        }
        NavigationMenuView navigationMenuView2 = l51Var.a;
        navigationMenuView2.setPadding(0, navigationMenuView2.getPaddingTop(), 0, windowInsetsCompat.getSystemWindowInsetBottom());
        ViewCompat.dispatchApplyWindowInsets(l51Var.b, windowInsetsCompat);
    }

    @Override // android.widget.FrameLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        int mode = View.MeasureSpec.getMode(i);
        int i3 = this.k;
        if (mode == Integer.MIN_VALUE) {
            i = View.MeasureSpec.makeMeasureSpec(Math.min(View.MeasureSpec.getSize(i), i3), BasicMeasure.EXACTLY);
        } else if (mode == 0) {
            i = View.MeasureSpec.makeMeasureSpec(i3, BasicMeasure.EXACTLY);
        }
        super.onMeasure(i, i2);
    }

    @Override // android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        if (!(parcelable instanceof x51)) {
            super.onRestoreInstanceState(parcelable);
            return;
        }
        x51 x51Var = (x51) parcelable;
        super.onRestoreInstanceState(x51Var.a);
        this.h.restorePresenterStates(x51Var.menuState);
    }

    @Override // android.view.View
    public final Parcelable onSaveInstanceState() {
        x51 x51Var = new x51(super.onSaveInstanceState());
        Bundle bundle = new Bundle();
        x51Var.menuState = bundle;
        this.h.savePresenterStates(bundle);
        return x51Var;
    }

    @Override // android.view.View
    public final void onSizeChanged(int i, int i2, int i3, int i4) {
        super.onSizeChanged(i, i2, i3, i4);
        c(i, i2);
    }

    public void removeHeaderView(View view) {
        l51 l51Var = this.i;
        l51Var.b.removeView(view);
        if (l51Var.b.getChildCount() > 0) {
            return;
        }
        NavigationMenuView navigationMenuView = l51Var.a;
        navigationMenuView.setPadding(0, l51Var.A, 0, navigationMenuView.getPaddingBottom());
    }

    public void setBottomInsetScrimEnabled(boolean z2) {
        this.p = z2;
    }

    public void setCheckedItem(MenuItem menuItem) {
        MenuItem menuItemFindItem = this.h.findItem(menuItem.getItemId());
        if (menuItemFindItem == null) {
            jj1.h("Called setCheckedItem(MenuItem) with an item that is not in the current menu.");
        } else {
            this.i.f.b((MenuItemImpl) menuItemFindItem);
        }
    }

    public void setDividerInsetEnd(int i) {
        l51 l51Var = this.i;
        l51Var.u = i;
        l51Var.updateMenuView(false);
    }

    public void setDividerInsetStart(int i) {
        l51 l51Var = this.i;
        l51Var.t = i;
        l51Var.updateMenuView(false);
    }

    @Override // android.view.View
    public void setElevation(float f) {
        super.setElevation(f);
        e03.w(this, f);
    }

    public void setForceCompatClippingEnabled(boolean z2) {
        bu1 bu1Var = this.t;
        if (z2 != bu1Var.a) {
            bu1Var.a = z2;
            bu1Var.a(this);
        }
    }

    public void setItemBackground(Drawable drawable) {
        l51 l51Var = this.i;
        l51Var.n = drawable;
        l51Var.updateMenuView(false);
    }

    public void setItemBackgroundResource(int i) {
        setItemBackground(ContextCompat.getDrawable(getContext(), i));
    }

    public void setItemHorizontalPadding(int i) {
        l51 l51Var = this.i;
        l51Var.p = i;
        l51Var.updateMenuView(false);
    }

    public void setItemHorizontalPaddingResource(int i) {
        int dimensionPixelSize = getResources().getDimensionPixelSize(i);
        l51 l51Var = this.i;
        l51Var.p = dimensionPixelSize;
        l51Var.updateMenuView(false);
    }

    public void setItemIconPadding(int i) {
        l51 l51Var = this.i;
        l51Var.r = i;
        l51Var.updateMenuView(false);
    }

    public void setItemIconPaddingResource(int i) {
        int dimensionPixelSize = getResources().getDimensionPixelSize(i);
        l51 l51Var = this.i;
        l51Var.r = dimensionPixelSize;
        l51Var.updateMenuView(false);
    }

    public void setItemIconSize(int i) {
        l51 l51Var = this.i;
        if (l51Var.s != i) {
            l51Var.s = i;
            l51Var.x = true;
            l51Var.updateMenuView(false);
        }
    }

    public void setItemIconTintList(ColorStateList colorStateList) {
        l51 l51Var = this.i;
        l51Var.m = colorStateList;
        l51Var.updateMenuView(false);
    }

    public void setItemMaxLines(int i) {
        l51 l51Var = this.i;
        l51Var.z = i;
        l51Var.updateMenuView(false);
    }

    public void setItemTextAppearance(int i) {
        l51 l51Var = this.i;
        l51Var.j = i;
        l51Var.updateMenuView(false);
    }

    public void setItemTextAppearanceActiveBoldEnabled(boolean z2) {
        l51 l51Var = this.i;
        l51Var.k = z2;
        l51Var.updateMenuView(false);
    }

    public void setItemTextColor(ColorStateList colorStateList) {
        l51 l51Var = this.i;
        l51Var.l = colorStateList;
        l51Var.updateMenuView(false);
    }

    public void setItemVerticalPadding(int i) {
        l51 l51Var = this.i;
        l51Var.q = i;
        l51Var.updateMenuView(false);
    }

    public void setItemVerticalPaddingResource(int i) {
        int dimensionPixelSize = getResources().getDimensionPixelSize(i);
        l51 l51Var = this.i;
        l51Var.q = dimensionPixelSize;
        l51Var.updateMenuView(false);
    }

    public void setNavigationItemSelectedListener(OnNavigationItemSelectedListener onNavigationItemSelectedListener) {
        this.j = onNavigationItemSelectedListener;
    }

    @Override // android.view.View
    public void setOverScrollMode(int i) {
        super.setOverScrollMode(i);
        l51 l51Var = this.i;
        if (l51Var != null) {
            l51Var.C = i;
            NavigationMenuView navigationMenuView = l51Var.a;
            if (navigationMenuView != null) {
                navigationMenuView.setOverScrollMode(i);
            }
        }
    }

    public void setSubheaderInsetEnd(int i) {
        l51 l51Var = this.i;
        l51Var.w = i;
        l51Var.updateMenuView(false);
    }

    public void setSubheaderInsetStart(int i) {
        l51 l51Var = this.i;
        l51Var.v = i;
        l51Var.updateMenuView(false);
    }

    public void setTopInsetScrimEnabled(boolean z2) {
        this.o = z2;
    }

    @Override // defpackage.fw0
    public void startBackProgress(BackEventCompat backEventCompat) {
        d();
        this.u.b = backEventCompat;
    }

    @Override // defpackage.fw0
    public void updateBackProgress(BackEventCompat backEventCompat) {
        int i = ((DrawerLayout.LayoutParams) d().second).gravity;
        px0 px0Var = this.u;
        if (px0Var.b == null) {
            Log.w("MaterialBackHelper", "Must call startBackProgress() before updateBackProgress()");
        }
        BackEventCompat backEventCompat2 = px0Var.b;
        px0Var.b = backEventCompat;
        if (backEventCompat2 != null) {
            px0Var.d(i, backEventCompat.getProgress(), backEventCompat.getSwipeEdge() == 0);
        }
        if (this.r) {
            this.q = k7.c(px0Var.a.getInterpolation(backEventCompat.getProgress()), 0, this.s);
            c(getWidth(), getHeight());
        }
    }

    public void setCheckedItem(int i) {
        MenuItem menuItemFindItem = this.h.findItem(i);
        if (menuItemFindItem != null) {
            this.i.f.b((MenuItemImpl) menuItemFindItem);
        }
    }

    public NavigationView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.navigationViewStyle);
    }

    public NavigationView(Context context) {
        this(context, null);
    }
}
