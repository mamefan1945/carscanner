package com.google.android.material.materialswitch;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.LayerDrawable;
import android.util.AttributeSet;
import android.view.View;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.appcompat.widget.SwitchCompat;
import androidx.core.graphics.ColorUtils;
import androidx.core.graphics.drawable.DrawableCompat;
import defpackage.a32;
import defpackage.di1;
import defpackage.nf1;
import defpackage.rx0;
import defpackage.u00;
import defpackage.uh1;
import defpackage.vd2;
import defpackage.y12;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MaterialSwitch extends SwitchCompat {
    public static final int n = uh1.Widget_Material3_CompoundButton_MaterialSwitch;
    public static final int[] o = {nf1.state_with_icon};
    public Drawable a;
    public Drawable b;
    public int c;
    public Drawable d;
    public Drawable e;
    public ColorStateList f;
    public ColorStateList g;
    public PorterDuff.Mode h;
    public ColorStateList i;
    public ColorStateList j;
    public PorterDuff.Mode k;
    public int[] l;
    public int[] m;

    /* JADX WARN: Illegal instructions before constructor call */
    public MaterialSwitch(Context context, AttributeSet attributeSet, int i) {
        int i2 = n;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.c = -1;
        Context context2 = getContext();
        this.a = super.getThumbDrawable();
        this.f = super.getThumbTintList();
        super.setThumbTintList(null);
        this.d = super.getTrackDrawable();
        this.i = super.getTrackTintList();
        super.setTrackTintList(null);
        a32 a32VarE = y12.e(context2, attributeSet, di1.MaterialSwitch, i, i2, new int[0]);
        this.b = a32VarE.b(di1.MaterialSwitch_thumbIcon);
        int i3 = di1.MaterialSwitch_thumbIconSize;
        TypedArray typedArray = a32VarE.b;
        this.c = typedArray.getDimensionPixelSize(i3, -1);
        this.g = a32VarE.a(di1.MaterialSwitch_thumbIconTint);
        int i4 = typedArray.getInt(di1.MaterialSwitch_thumbIconTintMode, -1);
        PorterDuff.Mode mode = PorterDuff.Mode.SRC_IN;
        this.h = vd2.g(i4, mode);
        this.e = a32VarE.b(di1.MaterialSwitch_trackDecoration);
        this.j = a32VarE.a(di1.MaterialSwitch_trackDecorationTint);
        this.k = vd2.g(typedArray.getInt(di1.MaterialSwitch_trackDecorationTintMode, -1), mode);
        a32VarE.g();
        setEnforceSwitchWidth(false);
        c();
        d();
    }

    private static void setInterpolatedDrawableTintIfPossible(Drawable drawable, ColorStateList colorStateList, int[] iArr, int[] iArr2, float f) {
        if (drawable == null || colorStateList == null) {
            return;
        }
        DrawableCompat.setTint(drawable, ColorUtils.blendARGB(colorStateList.getColorForState(iArr, 0), colorStateList.getColorForState(iArr2, 0), f));
    }

    public final void c() {
        this.a = u00.b(this.a, this.f, getThumbTintMode());
        this.b = u00.b(this.b, this.g, this.h);
        e();
        Drawable drawable = this.a;
        Drawable drawable2 = this.b;
        int i = this.c;
        super.setThumbDrawable(u00.a(drawable, drawable2, i, i));
        refreshDrawableState();
    }

    public final void d() {
        this.d = u00.b(this.d, this.i, getTrackTintMode());
        this.e = u00.b(this.e, this.j, this.k);
        e();
        Drawable layerDrawable = this.d;
        if (layerDrawable != null && this.e != null) {
            layerDrawable = new LayerDrawable(new Drawable[]{this.d, this.e});
        } else if (layerDrawable == null) {
            layerDrawable = this.e;
        }
        if (layerDrawable != null) {
            setSwitchMinWidth(layerDrawable.getIntrinsicWidth());
        }
        super.setTrackDrawable(layerDrawable);
    }

    public final void e() {
        if (this.f == null && this.g == null && this.i == null && this.j == null) {
            return;
        }
        float thumbPosition = getThumbPosition();
        ColorStateList colorStateList = this.f;
        if (colorStateList != null) {
            setInterpolatedDrawableTintIfPossible(this.a, colorStateList, this.l, this.m, thumbPosition);
        }
        ColorStateList colorStateList2 = this.g;
        if (colorStateList2 != null) {
            setInterpolatedDrawableTintIfPossible(this.b, colorStateList2, this.l, this.m, thumbPosition);
        }
        ColorStateList colorStateList3 = this.i;
        if (colorStateList3 != null) {
            setInterpolatedDrawableTintIfPossible(this.d, colorStateList3, this.l, this.m, thumbPosition);
        }
        ColorStateList colorStateList4 = this.j;
        if (colorStateList4 != null) {
            setInterpolatedDrawableTintIfPossible(this.e, colorStateList4, this.l, this.m, thumbPosition);
        }
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public Drawable getThumbDrawable() {
        return this.a;
    }

    public Drawable getThumbIconDrawable() {
        return this.b;
    }

    public int getThumbIconSize() {
        return this.c;
    }

    public ColorStateList getThumbIconTintList() {
        return this.g;
    }

    public PorterDuff.Mode getThumbIconTintMode() {
        return this.h;
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public ColorStateList getThumbTintList() {
        return this.f;
    }

    public Drawable getTrackDecorationDrawable() {
        return this.e;
    }

    public ColorStateList getTrackDecorationTintList() {
        return this.j;
    }

    public PorterDuff.Mode getTrackDecorationTintMode() {
        return this.k;
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public Drawable getTrackDrawable() {
        return this.d;
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public ColorStateList getTrackTintList() {
        return this.i;
    }

    @Override // android.view.View
    public final void invalidate() {
        e();
        super.invalidate();
    }

    @Override // androidx.appcompat.widget.SwitchCompat, android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final int[] onCreateDrawableState(int i) {
        int[] iArrOnCreateDrawableState = super.onCreateDrawableState(i + 1);
        if (this.b != null) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, o);
        }
        int[] iArr = new int[iArrOnCreateDrawableState.length];
        int i2 = 0;
        for (int i3 : iArrOnCreateDrawableState) {
            if (i3 != 16842912) {
                iArr[i2] = i3;
                i2++;
            }
        }
        this.l = iArr;
        this.m = u00.c(iArrOnCreateDrawableState);
        return iArrOnCreateDrawableState;
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public void setThumbDrawable(Drawable drawable) {
        this.a = drawable;
        c();
    }

    public void setThumbIconDrawable(Drawable drawable) {
        this.b = drawable;
        c();
    }

    public void setThumbIconResource(int i) {
        setThumbIconDrawable(AppCompatResources.getDrawable(getContext(), i));
    }

    public void setThumbIconSize(int i) {
        if (this.c != i) {
            this.c = i;
            c();
        }
    }

    public void setThumbIconTintList(ColorStateList colorStateList) {
        this.g = colorStateList;
        c();
    }

    public void setThumbIconTintMode(PorterDuff.Mode mode) {
        this.h = mode;
        c();
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public void setThumbTintList(ColorStateList colorStateList) {
        this.f = colorStateList;
        c();
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public void setThumbTintMode(PorterDuff.Mode mode) {
        super.setThumbTintMode(mode);
        c();
    }

    public void setTrackDecorationDrawable(Drawable drawable) {
        this.e = drawable;
        d();
    }

    public void setTrackDecorationResource(int i) {
        setTrackDecorationDrawable(AppCompatResources.getDrawable(getContext(), i));
    }

    public void setTrackDecorationTintList(ColorStateList colorStateList) {
        this.j = colorStateList;
        d();
    }

    public void setTrackDecorationTintMode(PorterDuff.Mode mode) {
        this.k = mode;
        d();
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public void setTrackDrawable(Drawable drawable) {
        this.d = drawable;
        d();
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public void setTrackTintList(ColorStateList colorStateList) {
        this.i = colorStateList;
        d();
    }

    @Override // androidx.appcompat.widget.SwitchCompat
    public void setTrackTintMode(PorterDuff.Mode mode) {
        super.setTrackTintMode(mode);
        d();
    }

    public MaterialSwitch(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.materialSwitchStyle);
    }

    public MaterialSwitch(Context context) {
        this(context, null);
    }
}
