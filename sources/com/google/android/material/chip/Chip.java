package com.google.android.material.chip;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.InsetDrawable;
import android.graphics.drawable.RippleDrawable;
import android.text.TextPaint;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.util.Log;
import android.util.TypedValue;
import android.view.KeyEvent;
import android.view.MotionEvent;
import android.view.PointerIcon;
import android.view.View;
import android.view.ViewParent;
import android.view.accessibility.AccessibilityNodeInfo;
import android.widget.CompoundButton;
import android.widget.TextView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.appcompat.widget.AppCompatCheckBox;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.PointerIconCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.android.material.chip.Chip;
import com.google.android.material.shape.ShapeAppearanceModel;
import defpackage.au1;
import defpackage.bm1;
import defpackage.di1;
import defpackage.e03;
import defpackage.em;
import defpackage.fm;
import defpackage.gi0;
import defpackage.gm;
import defpackage.gx0;
import defpackage.hm;
import defpackage.hx0;
import defpackage.im;
import defpackage.k12;
import defpackage.nf;
import defpackage.nf1;
import defpackage.nx0;
import defpackage.om;
import defpackage.pg1;
import defpackage.qf;
import defpackage.rx0;
import defpackage.s12;
import defpackage.uh1;
import defpackage.vd2;
import defpackage.x11;
import defpackage.y12;
import java.lang.ref.WeakReference;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Chip extends AppCompatCheckBox implements hm, au1, hx0 {
    public static final int t = uh1.Widget_MaterialComponents_Chip_Action;
    public static final Rect u = new Rect();
    public static final int[] v = {R.attr.state_selected};
    public static final int[] w = {R.attr.state_checkable};
    public im a;
    public InsetDrawable b;
    public RippleDrawable c;
    public View.OnClickListener d;
    public CompoundButton.OnCheckedChangeListener e;
    public gx0 f;
    public boolean g;
    public boolean h;
    public boolean i;
    public boolean j;
    public boolean k;
    public int l;
    public int m;
    public CharSequence n;
    public final gm o;
    public boolean p;
    public final Rect q;
    public final RectF r;
    public final em s;

    /* JADX WARN: Illegal instructions before constructor call */
    public Chip(Context context, AttributeSet attributeSet, int i) {
        int resourceId;
        int i2 = t;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.q = new Rect();
        this.r = new RectF();
        byte b = 0;
        this.s = new em(this, (byte) 0);
        Context context2 = getContext();
        if (attributeSet != null) {
            if (attributeSet.getAttributeValue("http://schemas.android.com/apk/res/android", "background") != null) {
                Log.w("Chip", "Do not set the background; Chip manages its own background drawable.");
            }
            if (attributeSet.getAttributeValue("http://schemas.android.com/apk/res/android", "drawableLeft") != null) {
                gi0.i("Please set left drawable using R.attr#chipIcon.");
                throw null;
            }
            if (attributeSet.getAttributeValue("http://schemas.android.com/apk/res/android", "drawableStart") != null) {
                gi0.i("Please set start drawable using R.attr#chipIcon.");
                throw null;
            }
            if (attributeSet.getAttributeValue("http://schemas.android.com/apk/res/android", "drawableEnd") != null) {
                gi0.i("Please set end drawable using R.attr#closeIcon.");
                throw null;
            }
            if (attributeSet.getAttributeValue("http://schemas.android.com/apk/res/android", "drawableRight") != null) {
                gi0.i("Please set end drawable using R.attr#closeIcon.");
                throw null;
            }
            if (!attributeSet.getAttributeBooleanValue("http://schemas.android.com/apk/res/android", "singleLine", true) || attributeSet.getAttributeIntValue("http://schemas.android.com/apk/res/android", "lines", 1) != 1 || attributeSet.getAttributeIntValue("http://schemas.android.com/apk/res/android", "minLines", 1) != 1 || attributeSet.getAttributeIntValue("http://schemas.android.com/apk/res/android", "maxLines", 1) != 1) {
                gi0.i("Chip does not support multi-line text");
                throw null;
            }
            if (attributeSet.getAttributeIntValue("http://schemas.android.com/apk/res/android", "gravity", 8388627) != 8388627) {
                Log.w("Chip", "Chip text must be vertically center and start aligned");
            }
        }
        im imVar = new im(context2, attributeSet, i);
        int[] iArr = di1.Chip;
        TypedArray typedArrayD = y12.d(imVar.f0, attributeSet, iArr, i, i2, new int[0]);
        int i3 = di1.Chip_shapeAppearance;
        imVar.G0 = typedArrayD.hasValue(i3);
        int i4 = di1.Chip_chipSurfaceColor;
        Context context3 = imVar.f0;
        ColorStateList colorStateListB = nx0.b(context3, typedArrayD, i4);
        if (imVar.y != colorStateListB) {
            imVar.y = colorStateListB;
            imVar.onStateChange(imVar.getState());
        }
        ColorStateList colorStateListB2 = nx0.b(context3, typedArrayD, di1.Chip_chipBackgroundColor);
        if (imVar.z != colorStateListB2) {
            imVar.z = colorStateListB2;
            imVar.onStateChange(imVar.getState());
        }
        float dimension = typedArrayD.getDimension(di1.Chip_chipMinHeight, qf.HUE_RED);
        if (imVar.A != dimension) {
            imVar.A = dimension;
            imVar.invalidateSelf();
            imVar.o();
        }
        int i5 = di1.Chip_chipCornerRadius;
        if (typedArrayD.hasValue(i5)) {
            imVar.u(typedArrayD.getDimension(i5, qf.HUE_RED));
        }
        imVar.z(nx0.b(context3, typedArrayD, di1.Chip_chipStrokeColor));
        imVar.A(typedArrayD.getDimension(di1.Chip_chipStrokeWidth, qf.HUE_RED));
        imVar.J(nx0.b(context3, typedArrayD, di1.Chip_rippleColor));
        String text = typedArrayD.getText(di1.Chip_android_text);
        text = text == null ? "" : text;
        boolean zEquals = TextUtils.equals(imVar.F, text);
        s12 s12Var = imVar.l0;
        if (!zEquals) {
            imVar.F = text;
            s12Var.e = true;
            imVar.invalidateSelf();
            imVar.o();
        }
        int i6 = di1.Chip_android_textAppearance;
        k12 k12Var = (!typedArrayD.hasValue(i6) || (resourceId = typedArrayD.getResourceId(i6, 0)) == 0) ? null : new k12(context3, resourceId);
        k12Var.b = typedArrayD.getDimension(di1.Chip_android_textSize, k12Var.b);
        s12Var.c(k12Var, context3);
        int i7 = typedArrayD.getInt(di1.Chip_android_ellipsize, 0);
        if (i7 == 1) {
            imVar.D0 = TextUtils.TruncateAt.START;
        } else if (i7 == 2) {
            imVar.D0 = TextUtils.TruncateAt.MIDDLE;
        } else if (i7 == 3) {
            imVar.D0 = TextUtils.TruncateAt.END;
        }
        imVar.y(typedArrayD.getBoolean(di1.Chip_chipIconVisible, false));
        if (attributeSet != null && attributeSet.getAttributeValue("http://schemas.android.com/apk/res-auto", "chipIconEnabled") != null && attributeSet.getAttributeValue("http://schemas.android.com/apk/res-auto", "chipIconVisible") == null) {
            imVar.y(typedArrayD.getBoolean(di1.Chip_chipIconEnabled, false));
        }
        imVar.v(nx0.d(context3, typedArrayD, di1.Chip_chipIcon));
        int i8 = di1.Chip_chipIconTint;
        if (typedArrayD.hasValue(i8)) {
            imVar.x(nx0.b(context3, typedArrayD, i8));
        }
        imVar.w(typedArrayD.getDimension(di1.Chip_chipIconSize, -1.0f));
        imVar.G(typedArrayD.getBoolean(di1.Chip_closeIconVisible, false));
        if (attributeSet != null && attributeSet.getAttributeValue("http://schemas.android.com/apk/res-auto", "closeIconEnabled") != null && attributeSet.getAttributeValue("http://schemas.android.com/apk/res-auto", "closeIconVisible") == null) {
            imVar.G(typedArrayD.getBoolean(di1.Chip_closeIconEnabled, false));
        }
        imVar.B(nx0.d(context3, typedArrayD, di1.Chip_closeIcon));
        imVar.F(nx0.b(context3, typedArrayD, di1.Chip_closeIconTint));
        imVar.D(typedArrayD.getDimension(di1.Chip_closeIconSize, qf.HUE_RED));
        imVar.q(typedArrayD.getBoolean(di1.Chip_android_checkable, false));
        imVar.t(typedArrayD.getBoolean(di1.Chip_checkedIconVisible, false));
        if (attributeSet != null && attributeSet.getAttributeValue("http://schemas.android.com/apk/res-auto", "checkedIconEnabled") != null && attributeSet.getAttributeValue("http://schemas.android.com/apk/res-auto", "checkedIconVisible") == null) {
            imVar.t(typedArrayD.getBoolean(di1.Chip_checkedIconEnabled, false));
        }
        imVar.r(nx0.d(context3, typedArrayD, di1.Chip_checkedIcon));
        int i9 = di1.Chip_checkedIconTint;
        if (typedArrayD.hasValue(i9)) {
            imVar.s(nx0.b(context3, typedArrayD, i9));
        }
        imVar.V = x11.a(context3, typedArrayD, di1.Chip_showMotionSpec);
        imVar.W = x11.a(context3, typedArrayD, di1.Chip_hideMotionSpec);
        float dimension2 = typedArrayD.getDimension(di1.Chip_chipStartPadding, qf.HUE_RED);
        if (imVar.X != dimension2) {
            imVar.X = dimension2;
            imVar.invalidateSelf();
            imVar.o();
        }
        imVar.I(typedArrayD.getDimension(di1.Chip_iconStartPadding, qf.HUE_RED));
        imVar.H(typedArrayD.getDimension(di1.Chip_iconEndPadding, qf.HUE_RED));
        float dimension3 = typedArrayD.getDimension(di1.Chip_textStartPadding, qf.HUE_RED);
        if (imVar.a0 != dimension3) {
            imVar.a0 = dimension3;
            imVar.invalidateSelf();
            imVar.o();
        }
        float dimension4 = typedArrayD.getDimension(di1.Chip_textEndPadding, qf.HUE_RED);
        if (imVar.b0 != dimension4) {
            imVar.b0 = dimension4;
            imVar.invalidateSelf();
            imVar.o();
        }
        imVar.E(typedArrayD.getDimension(di1.Chip_closeIconStartPadding, qf.HUE_RED));
        imVar.C(typedArrayD.getDimension(di1.Chip_closeIconEndPadding, qf.HUE_RED));
        float dimension5 = typedArrayD.getDimension(di1.Chip_chipEndPadding, qf.HUE_RED);
        if (imVar.e0 != dimension5) {
            imVar.e0 = dimension5;
            imVar.invalidateSelf();
            imVar.o();
        }
        imVar.F0 = typedArrayD.getDimensionPixelSize(di1.Chip_android_maxWidth, Integer.MAX_VALUE);
        typedArrayD.recycle();
        y12.a(context2, attributeSet, i, i2);
        y12.b(context2, attributeSet, iArr, i, i2, new int[0]);
        TypedArray typedArrayObtainStyledAttributes = context2.obtainStyledAttributes(attributeSet, iArr, i, i2);
        this.k = typedArrayObtainStyledAttributes.getBoolean(di1.Chip_ensureMinTouchTargetSize, false);
        this.m = (int) Math.ceil(typedArrayObtainStyledAttributes.getDimension(di1.Chip_chipMinTouchTargetSize, (float) Math.ceil(vd2.c(getContext(), 48))));
        typedArrayObtainStyledAttributes.recycle();
        setChipDrawable(imVar);
        imVar.setElevation(ViewCompat.getElevation(this));
        y12.a(context2, attributeSet, i, i2);
        y12.b(context2, attributeSet, iArr, i, i2, new int[0]);
        TypedArray typedArrayObtainStyledAttributes2 = context2.obtainStyledAttributes(attributeSet, iArr, i, i2);
        boolean zHasValue = typedArrayObtainStyledAttributes2.hasValue(i3);
        typedArrayObtainStyledAttributes2.recycle();
        this.o = new gm(this, this);
        d();
        if (!zHasValue) {
            setOutlineProvider(new fm(this, b));
        }
        setChecked(this.g);
        setText(imVar.F);
        setEllipsize(imVar.D0);
        h();
        if (!this.a.E0) {
            setLines(1);
            setHorizontallyScrolling(true);
        }
        setGravity(8388627);
        g();
        if (this.k) {
            setMinHeight(this.m);
        }
        this.l = ViewCompat.getLayoutDirection(this);
        super.setOnCheckedChangeListener(new CompoundButton.OnCheckedChangeListener() { // from class: dm
            @Override // android.widget.CompoundButton.OnCheckedChangeListener
            public final void onCheckedChanged(CompoundButton compoundButton, boolean z) {
                int i10 = Chip.t;
                Chip chip = this.a;
                gx0 gx0Var = chip.f;
                if (gx0Var != null) {
                    vl vlVar = (vl) ((gv0) gx0Var).b;
                    if (!z ? vlVar.e(chip, vlVar.e) : vlVar.a(chip)) {
                        vlVar.d();
                    }
                }
                CompoundButton.OnCheckedChangeListener onCheckedChangeListener = chip.e;
                if (onCheckedChangeListener != null) {
                    onCheckedChangeListener.onCheckedChanged(compoundButton, z);
                }
            }
        });
    }

    /* JADX INFO: Access modifiers changed from: private */
    public RectF getCloseIconTouchBounds() {
        RectF rectF = this.r;
        rectF.setEmpty();
        im imVar = this.a;
        if (imVar != null) {
            Drawable drawable = imVar.M;
            if ((drawable != null ? DrawableCompat.unwrap(drawable) : null) != null && this.d != null) {
                im imVar2 = this.a;
                Rect bounds = imVar2.getBounds();
                rectF.setEmpty();
                if (imVar2.M()) {
                    float f = imVar2.e0 + imVar2.d0 + imVar2.P + imVar2.c0 + imVar2.b0;
                    if (DrawableCompat.getLayoutDirection(imVar2) == 0) {
                        float f2 = bounds.right;
                        rectF.right = f2;
                        rectF.left = f2 - f;
                    } else {
                        float f3 = bounds.left;
                        rectF.left = f3;
                        rectF.right = f3 + f;
                    }
                    rectF.top = bounds.top;
                    rectF.bottom = bounds.bottom;
                }
            }
        }
        return rectF;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public Rect getCloseIconTouchBoundsInt() {
        RectF closeIconTouchBounds = getCloseIconTouchBounds();
        int i = (int) closeIconTouchBounds.left;
        int i2 = (int) closeIconTouchBounds.top;
        int i3 = (int) closeIconTouchBounds.right;
        int i4 = (int) closeIconTouchBounds.bottom;
        Rect rect = this.q;
        rect.set(i, i2, i3, i4);
        return rect;
    }

    private k12 getTextAppearance() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.l0.g;
        }
        return null;
    }

    private void setCloseIconHovered(boolean z) {
        if (this.i != z) {
            this.i = z;
            refreshDrawableState();
        }
    }

    private void setCloseIconPressed(boolean z) {
        if (this.h != z) {
            this.h = z;
            refreshDrawableState();
        }
    }

    public final void c(int i) {
        this.m = i;
        if (!this.k) {
            InsetDrawable insetDrawable = this.b;
            if (insetDrawable == null) {
                e();
                return;
            } else {
                if (insetDrawable != null) {
                    this.b = null;
                    setMinWidth(0);
                    setMinHeight((int) getChipMinHeight());
                    e();
                    return;
                }
                return;
            }
        }
        int iMax = Math.max(0, i - ((int) this.a.A));
        int iMax2 = Math.max(0, i - this.a.getIntrinsicWidth());
        if (iMax2 <= 0 && iMax <= 0) {
            InsetDrawable insetDrawable2 = this.b;
            if (insetDrawable2 == null) {
                e();
                return;
            } else {
                if (insetDrawable2 != null) {
                    this.b = null;
                    setMinWidth(0);
                    setMinHeight((int) getChipMinHeight());
                    e();
                    return;
                }
                return;
            }
        }
        int i2 = iMax2 > 0 ? iMax2 / 2 : 0;
        int i3 = iMax > 0 ? iMax / 2 : 0;
        if (this.b != null) {
            Rect rect = new Rect();
            this.b.getPadding(rect);
            if (rect.top == i3 && rect.bottom == i3 && rect.left == i2 && rect.right == i2) {
                e();
                return;
            }
        }
        if (getMinHeight() != i) {
            setMinHeight(i);
        }
        if (getMinWidth() != i) {
            setMinWidth(i);
        }
        this.b = new InsetDrawable((Drawable) this.a, i2, i3, i2, i3);
        e();
    }

    public final void d() {
        im imVar;
        im imVar2 = this.a;
        if (imVar2 != null) {
            Drawable drawable = imVar2.M;
            if ((drawable != null ? DrawableCompat.unwrap(drawable) : null) != null && (imVar = this.a) != null && imVar.L && this.d != null) {
                ViewCompat.setAccessibilityDelegate(this, this.o);
                this.p = true;
                return;
            }
        }
        ViewCompat.setAccessibilityDelegate(this, null);
        this.p = false;
    }

    @Override // android.view.View
    public final boolean dispatchHoverEvent(MotionEvent motionEvent) {
        if (this.p) {
            return this.o.d(motionEvent) || super.dispatchHoverEvent(motionEvent);
        }
        return super.dispatchHoverEvent(motionEvent);
    }

    /* JADX WARN: Code duplicated, block: B:31:0x0057  */
    /* JADX WARN: Code duplicated, block: B:37:0x0067  */
    @Override // android.view.View
    public final boolean dispatchKeyEvent(KeyEvent keyEvent) {
        int i;
        if (!this.p) {
            return super.dispatchKeyEvent(keyEvent);
        }
        gm gmVar = this.o;
        gmVar.getClass();
        boolean zH = false;
        int i2 = 0;
        zH = false;
        zH = false;
        zH = false;
        zH = false;
        zH = false;
        if (keyEvent.getAction() != 1) {
            int keyCode = keyEvent.getKeyCode();
            if (keyCode != 61) {
                int i3 = 66;
                if (keyCode != 66) {
                    switch (keyCode) {
                        case 19:
                        case 20:
                        case 21:
                        case 22:
                            if (keyEvent.hasNoModifiers()) {
                                if (keyCode == 19) {
                                    i3 = 33;
                                } else if (keyCode == 21) {
                                    i3 = 17;
                                } else if (keyCode != 22) {
                                    i3 = 130;
                                }
                                int repeatCount = keyEvent.getRepeatCount() + 1;
                                boolean z = false;
                                while (i2 < repeatCount && gmVar.h(i3, null)) {
                                    i2++;
                                    z = true;
                                }
                                zH = z;
                            }
                            break;
                        case 23:
                            if (keyEvent.hasNoModifiers() && keyEvent.getRepeatCount() == 0) {
                                i = gmVar.i;
                                if (i != Integer.MIN_VALUE) {
                                    gmVar.j(i, 16, null);
                                }
                                zH = true;
                            }
                            break;
                    }
                } else if (keyEvent.hasNoModifiers()) {
                    i = gmVar.i;
                    if (i != Integer.MIN_VALUE) {
                        gmVar.j(i, 16, null);
                    }
                    zH = true;
                }
            } else if (keyEvent.hasNoModifiers()) {
                zH = gmVar.h(2, null);
            } else if (keyEvent.hasModifiers(1)) {
                zH = gmVar.h(1, null);
            }
        }
        if (!zH || gmVar.i == Integer.MIN_VALUE) {
            return super.dispatchKeyEvent(keyEvent);
        }
        return true;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r2v0, types: [boolean, int] */
    @Override // androidx.appcompat.widget.AppCompatCheckBox, android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final void drawableStateChanged() {
        int i;
        super.drawableStateChanged();
        im imVar = this.a;
        boolean zP = false;
        if (imVar != null && im.n(imVar.M)) {
            im imVar2 = this.a;
            ?? IsEnabled = isEnabled();
            int i2 = IsEnabled;
            if (this.j) {
                i2 = IsEnabled + 1;
            }
            int i3 = i2;
            if (this.i) {
                i3 = i2 + 1;
            }
            int i4 = i3;
            if (this.h) {
                i4 = i3 + 1;
            }
            int i5 = i4;
            if (isChecked()) {
                i5 = i4 + 1;
            }
            int[] iArr = new int[i5];
            if (isEnabled()) {
                iArr[0] = 16842910;
                i = 1;
            } else {
                i = 0;
            }
            if (this.j) {
                iArr[i] = 16842908;
                i++;
            }
            if (this.i) {
                iArr[i] = 16843623;
                i++;
            }
            if (this.h) {
                iArr[i] = 16842919;
                i++;
            }
            if (isChecked()) {
                iArr[i] = 16842913;
            }
            if (!Arrays.equals(imVar2.z0, iArr)) {
                imVar2.z0 = iArr;
                if (imVar2.M()) {
                    zP = imVar2.p(imVar2.getState(), iArr);
                }
            }
        }
        if (zP) {
            invalidate();
        }
    }

    public final void e() {
        if (bm1.USE_FRAMEWORK_RIPPLE) {
            f();
            return;
        }
        im imVar = this.a;
        if (!imVar.A0) {
            imVar.A0 = true;
            imVar.B0 = bm1.c(imVar.E);
            imVar.onStateChange(imVar.getState());
        }
        ViewCompat.setBackground(this, getBackgroundDrawable());
        g();
        if (getBackgroundDrawable() == this.b && this.a.getCallback() == null) {
            this.a.setCallback(this.b);
        }
    }

    public final void f() {
        this.c = new RippleDrawable(bm1.c(this.a.E), getBackgroundDrawable(), null);
        im imVar = this.a;
        if (imVar.A0) {
            imVar.A0 = false;
            imVar.B0 = null;
            imVar.onStateChange(imVar.getState());
        }
        ViewCompat.setBackground(this, this.c);
        g();
    }

    public final void g() {
        im imVar;
        if (TextUtils.isEmpty(getText()) || (imVar = this.a) == null) {
            return;
        }
        int iK = (int) (imVar.k() + imVar.e0 + imVar.b0);
        im imVar2 = this.a;
        int iJ = (int) (imVar2.j() + imVar2.X + imVar2.a0);
        if (this.b != null) {
            Rect rect = new Rect();
            this.b.getPadding(rect);
            iJ += rect.left;
            iK += rect.right;
        }
        ViewCompat.setPaddingRelative(this, iJ, getPaddingTop(), iK, getPaddingBottom());
    }

    @Override // android.widget.CheckBox, android.widget.CompoundButton, android.widget.Button, android.widget.TextView, android.view.View
    public CharSequence getAccessibilityClassName() {
        if (!TextUtils.isEmpty(this.n)) {
            return this.n;
        }
        im imVar = this.a;
        if (imVar == null || !imVar.R) {
            return isClickable() ? "android.widget.Button" : "android.view.View";
        }
        ViewParent parent = getParent();
        return ((parent instanceof om) && ((om) parent).h.d) ? "android.widget.RadioButton" : "android.widget.Button";
    }

    public Drawable getBackgroundDrawable() {
        InsetDrawable insetDrawable = this.b;
        return insetDrawable == null ? this.a : insetDrawable;
    }

    public Drawable getCheckedIcon() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.T;
        }
        return null;
    }

    public ColorStateList getCheckedIconTint() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.U;
        }
        return null;
    }

    public ColorStateList getChipBackgroundColor() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.z;
        }
        return null;
    }

    public float getChipCornerRadius() {
        im imVar = this.a;
        return imVar != null ? Math.max(qf.HUE_RED, imVar.l()) : qf.HUE_RED;
    }

    public Drawable getChipDrawable() {
        return this.a;
    }

    public float getChipEndPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.e0 : qf.HUE_RED;
    }

    public Drawable getChipIcon() {
        Drawable drawable;
        im imVar = this.a;
        if (imVar == null || (drawable = imVar.H) == null) {
            return null;
        }
        return DrawableCompat.unwrap(drawable);
    }

    public float getChipIconSize() {
        im imVar = this.a;
        return imVar != null ? imVar.J : qf.HUE_RED;
    }

    public ColorStateList getChipIconTint() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.I;
        }
        return null;
    }

    public float getChipMinHeight() {
        im imVar = this.a;
        return imVar != null ? imVar.A : qf.HUE_RED;
    }

    public float getChipStartPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.X : qf.HUE_RED;
    }

    public ColorStateList getChipStrokeColor() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.C;
        }
        return null;
    }

    public float getChipStrokeWidth() {
        im imVar = this.a;
        return imVar != null ? imVar.D : qf.HUE_RED;
    }

    @Deprecated
    public CharSequence getChipText() {
        return getText();
    }

    public Drawable getCloseIcon() {
        Drawable drawable;
        im imVar = this.a;
        if (imVar == null || (drawable = imVar.M) == null) {
            return null;
        }
        return DrawableCompat.unwrap(drawable);
    }

    public CharSequence getCloseIconContentDescription() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.Q;
        }
        return null;
    }

    public float getCloseIconEndPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.d0 : qf.HUE_RED;
    }

    public float getCloseIconSize() {
        im imVar = this.a;
        return imVar != null ? imVar.P : qf.HUE_RED;
    }

    public float getCloseIconStartPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.c0 : qf.HUE_RED;
    }

    public ColorStateList getCloseIconTint() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.O;
        }
        return null;
    }

    @Override // android.widget.TextView
    public TextUtils.TruncateAt getEllipsize() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.D0;
        }
        return null;
    }

    @Override // android.widget.TextView, android.view.View
    public final void getFocusedRect(Rect rect) {
        if (this.p) {
            gm gmVar = this.o;
            if (gmVar.i == 1 || gmVar.h == 1) {
                rect.set(getCloseIconTouchBoundsInt());
                return;
            }
        }
        super.getFocusedRect(rect);
    }

    public x11 getHideMotionSpec() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.W;
        }
        return null;
    }

    public float getIconEndPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.Z : qf.HUE_RED;
    }

    public float getIconStartPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.Y : qf.HUE_RED;
    }

    public ColorStateList getRippleColor() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.E;
        }
        return null;
    }

    public ShapeAppearanceModel getShapeAppearanceModel() {
        return this.a.getShapeAppearanceModel();
    }

    public x11 getShowMotionSpec() {
        im imVar = this.a;
        if (imVar != null) {
            return imVar.V;
        }
        return null;
    }

    public float getTextEndPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.b0 : qf.HUE_RED;
    }

    public float getTextStartPadding() {
        im imVar = this.a;
        return imVar != null ? imVar.a0 : qf.HUE_RED;
    }

    public final void h() {
        TextPaint paint = getPaint();
        im imVar = this.a;
        if (imVar != null) {
            paint.drawableState = imVar.getState();
        }
        k12 textAppearance = getTextAppearance();
        if (textAppearance != null) {
            textAppearance.e(getContext(), paint, this.s);
        }
    }

    @Override // android.widget.TextView, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        e03.x(this, this.a);
    }

    @Override // android.widget.CompoundButton, android.widget.TextView, android.view.View
    public final int[] onCreateDrawableState(int i) {
        int[] iArrOnCreateDrawableState = super.onCreateDrawableState(i + 2);
        if (isChecked()) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, v);
        }
        im imVar = this.a;
        if (imVar != null && imVar.R) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, w);
        }
        return iArrOnCreateDrawableState;
    }

    @Override // android.widget.TextView, android.view.View
    public final void onFocusChanged(boolean z, int i, Rect rect) {
        super.onFocusChanged(z, i, rect);
        if (this.p) {
            gm gmVar = this.o;
            int i2 = gmVar.i;
            if (i2 != Integer.MIN_VALUE) {
                gmVar.a(i2);
            }
            if (z) {
                gmVar.h(i, rect);
            }
        }
    }

    @Override // android.view.View
    public final boolean onHoverEvent(MotionEvent motionEvent) {
        int actionMasked = motionEvent.getActionMasked();
        if (actionMasked == 7) {
            setCloseIconHovered(getCloseIconTouchBounds().contains(motionEvent.getX(), motionEvent.getY()));
        } else if (actionMasked == 10) {
            setCloseIconHovered(false);
        }
        return super.onHoverEvent(motionEvent);
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        int i;
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        accessibilityNodeInfo.setClassName(getAccessibilityClassName());
        im imVar = this.a;
        int i2 = 0;
        accessibilityNodeInfo.setCheckable(imVar != null && imVar.R);
        accessibilityNodeInfo.setClickable(isClickable());
        if (getParent() instanceof om) {
            om omVar = (om) getParent();
            AccessibilityNodeInfoCompat accessibilityNodeInfoCompatWrap = AccessibilityNodeInfoCompat.wrap(accessibilityNodeInfo);
            if (omVar.c) {
                int i3 = 0;
                while (true) {
                    if (i2 >= omVar.getChildCount()) {
                        i3 = -1;
                        break;
                    }
                    View childAt = omVar.getChildAt(i2);
                    if ((childAt instanceof Chip) && omVar.getChildAt(i2).getVisibility() == 0) {
                        if (((Chip) childAt) == this) {
                            break;
                        } else {
                            i3++;
                        }
                    }
                    i2++;
                }
                i = i3;
            } else {
                i = -1;
            }
            Object tag = getTag(pg1.row_index_key);
            accessibilityNodeInfoCompatWrap.setCollectionItemInfo(AccessibilityNodeInfoCompat.CollectionItemInfoCompat.obtain(tag instanceof Integer ? ((Integer) tag).intValue() : -1, 1, i, 1, false, isChecked()));
        }
    }

    @Override // android.widget.Button, android.widget.TextView, android.view.View
    public final PointerIcon onResolvePointerIcon(MotionEvent motionEvent, int i) {
        return (getCloseIconTouchBounds().contains(motionEvent.getX(), motionEvent.getY()) && isEnabled()) ? PointerIcon.getSystemIcon(getContext(), PointerIconCompat.TYPE_HAND) : super.onResolvePointerIcon(motionEvent, i);
    }

    @Override // android.widget.TextView, android.view.View
    public final void onRtlPropertiesChanged(int i) {
        super.onRtlPropertiesChanged(i);
        if (this.l != i) {
            this.l = i;
            g();
        }
    }

    @Override // android.widget.TextView, android.view.View
    public final boolean onTouchEvent(MotionEvent motionEvent) {
        boolean z;
        int actionMasked = motionEvent.getActionMasked();
        boolean zContains = getCloseIconTouchBounds().contains(motionEvent.getX(), motionEvent.getY());
        if (actionMasked != 0) {
            if (actionMasked != 1) {
                if (actionMasked != 2) {
                    if (actionMasked != 3) {
                    }
                } else if (this.h) {
                    if (!zContains) {
                        setCloseIconPressed(false);
                    }
                    z = true;
                }
                z = false;
            } else {
                if (this.h) {
                    playSoundEffect(0);
                    View.OnClickListener onClickListener = this.d;
                    if (onClickListener != null) {
                        onClickListener.onClick(this);
                    }
                    if (this.p) {
                        this.o.o(1, 1);
                    }
                    z = true;
                }
                setCloseIconPressed(false);
            }
            z = false;
            setCloseIconPressed(false);
        } else if (zContains) {
            setCloseIconPressed(true);
            z = true;
        } else {
            z = false;
        }
        return z || super.onTouchEvent(motionEvent);
    }

    public void setAccessibilityClassName(CharSequence charSequence) {
        this.n = charSequence;
    }

    @Override // android.view.View
    public void setBackground(Drawable drawable) {
        if (drawable == getBackgroundDrawable() || drawable == this.c) {
            super.setBackground(drawable);
        } else {
            Log.w("Chip", "Do not set the background; Chip manages its own background drawable.");
        }
    }

    @Override // android.view.View
    public void setBackgroundColor(int i) {
        Log.w("Chip", "Do not set the background color; Chip manages its own background drawable.");
    }

    @Override // androidx.appcompat.widget.AppCompatCheckBox, android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        if (drawable == getBackgroundDrawable() || drawable == this.c) {
            super.setBackgroundDrawable(drawable);
        } else {
            Log.w("Chip", "Do not set the background drawable; Chip manages its own background drawable.");
        }
    }

    @Override // androidx.appcompat.widget.AppCompatCheckBox, android.view.View
    public void setBackgroundResource(int i) {
        Log.w("Chip", "Do not set the background resource; Chip manages its own background drawable.");
    }

    @Override // android.view.View
    public void setBackgroundTintList(ColorStateList colorStateList) {
        Log.w("Chip", "Do not set the background tint list; Chip manages its own background drawable.");
    }

    @Override // android.view.View
    public void setBackgroundTintMode(PorterDuff.Mode mode) {
        Log.w("Chip", "Do not set the background tint mode; Chip manages its own background drawable.");
    }

    public void setCheckable(boolean z) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.q(z);
        }
    }

    public void setCheckableResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.q(imVar.f0.getResources().getBoolean(i));
        }
    }

    @Override // android.widget.CompoundButton, android.widget.Checkable
    public void setChecked(boolean z) {
        im imVar = this.a;
        if (imVar == null) {
            this.g = z;
        } else if (imVar.R) {
            super.setChecked(z);
        }
    }

    public void setCheckedIcon(Drawable drawable) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.r(drawable);
        }
    }

    @Deprecated
    public void setCheckedIconEnabled(boolean z) {
        setCheckedIconVisible(z);
    }

    @Deprecated
    public void setCheckedIconEnabledResource(int i) {
        setCheckedIconVisible(i);
    }

    public void setCheckedIconResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.r(AppCompatResources.getDrawable(imVar.f0, i));
        }
    }

    public void setCheckedIconTint(ColorStateList colorStateList) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.s(colorStateList);
        }
    }

    public void setCheckedIconTintResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.s(AppCompatResources.getColorStateList(imVar.f0, i));
        }
    }

    public void setCheckedIconVisible(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.t(imVar.f0.getResources().getBoolean(i));
        }
    }

    public void setChipBackgroundColor(ColorStateList colorStateList) {
        im imVar = this.a;
        if (imVar == null || imVar.z == colorStateList) {
            return;
        }
        imVar.z = colorStateList;
        imVar.onStateChange(imVar.getState());
    }

    public void setChipBackgroundColorResource(int i) {
        ColorStateList colorStateList;
        im imVar = this.a;
        if (imVar == null || imVar.z == (colorStateList = AppCompatResources.getColorStateList(imVar.f0, i))) {
            return;
        }
        imVar.z = colorStateList;
        imVar.onStateChange(imVar.getState());
    }

    @Deprecated
    public void setChipCornerRadius(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.u(f);
        }
    }

    @Deprecated
    public void setChipCornerRadiusResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.u(imVar.f0.getResources().getDimension(i));
        }
    }

    public void setChipDrawable(im imVar) {
        im imVar2 = this.a;
        if (imVar2 != imVar) {
            if (imVar2 != null) {
                imVar2.C0 = new WeakReference(null);
            }
            this.a = imVar;
            imVar.E0 = false;
            imVar.C0 = new WeakReference(this);
            c(this.m);
        }
    }

    public void setChipEndPadding(float f) {
        im imVar = this.a;
        if (imVar == null || imVar.e0 == f) {
            return;
        }
        imVar.e0 = f;
        imVar.invalidateSelf();
        imVar.o();
    }

    public void setChipEndPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            float dimension = imVar.f0.getResources().getDimension(i);
            if (imVar.e0 != dimension) {
                imVar.e0 = dimension;
                imVar.invalidateSelf();
                imVar.o();
            }
        }
    }

    public void setChipIcon(Drawable drawable) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.v(drawable);
        }
    }

    @Deprecated
    public void setChipIconEnabled(boolean z) {
        setChipIconVisible(z);
    }

    @Deprecated
    public void setChipIconEnabledResource(int i) {
        setChipIconVisible(i);
    }

    public void setChipIconResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.v(AppCompatResources.getDrawable(imVar.f0, i));
        }
    }

    public void setChipIconSize(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.w(f);
        }
    }

    public void setChipIconSizeResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.w(imVar.f0.getResources().getDimension(i));
        }
    }

    public void setChipIconTint(ColorStateList colorStateList) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.x(colorStateList);
        }
    }

    public void setChipIconTintResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.x(AppCompatResources.getColorStateList(imVar.f0, i));
        }
    }

    public void setChipIconVisible(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.y(imVar.f0.getResources().getBoolean(i));
        }
    }

    public void setChipMinHeight(float f) {
        im imVar = this.a;
        if (imVar == null || imVar.A == f) {
            return;
        }
        imVar.A = f;
        imVar.invalidateSelf();
        imVar.o();
    }

    public void setChipMinHeightResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            float dimension = imVar.f0.getResources().getDimension(i);
            if (imVar.A != dimension) {
                imVar.A = dimension;
                imVar.invalidateSelf();
                imVar.o();
            }
        }
    }

    public void setChipStartPadding(float f) {
        im imVar = this.a;
        if (imVar == null || imVar.X == f) {
            return;
        }
        imVar.X = f;
        imVar.invalidateSelf();
        imVar.o();
    }

    public void setChipStartPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            float dimension = imVar.f0.getResources().getDimension(i);
            if (imVar.X != dimension) {
                imVar.X = dimension;
                imVar.invalidateSelf();
                imVar.o();
            }
        }
    }

    public void setChipStrokeColor(ColorStateList colorStateList) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.z(colorStateList);
        }
    }

    public void setChipStrokeColorResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.z(AppCompatResources.getColorStateList(imVar.f0, i));
        }
    }

    public void setChipStrokeWidth(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.A(f);
        }
    }

    public void setChipStrokeWidthResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.A(imVar.f0.getResources().getDimension(i));
        }
    }

    @Deprecated
    public void setChipText(CharSequence charSequence) {
        setText(charSequence);
    }

    @Deprecated
    public void setChipTextResource(int i) {
        setText(getResources().getString(i));
    }

    public void setCloseIcon(Drawable drawable) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.B(drawable);
        }
        d();
    }

    public void setCloseIconContentDescription(CharSequence charSequence) {
        im imVar = this.a;
        if (imVar == null || imVar.Q == charSequence) {
            return;
        }
        nf nfVarC = nf.c();
        imVar.Q = nfVarC.d(charSequence, nfVarC.b);
        imVar.invalidateSelf();
    }

    @Deprecated
    public void setCloseIconEnabled(boolean z) {
        setCloseIconVisible(z);
    }

    @Deprecated
    public void setCloseIconEnabledResource(int i) {
        setCloseIconVisible(i);
    }

    public void setCloseIconEndPadding(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.C(f);
        }
    }

    public void setCloseIconEndPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.C(imVar.f0.getResources().getDimension(i));
        }
    }

    public void setCloseIconResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.B(AppCompatResources.getDrawable(imVar.f0, i));
        }
        d();
    }

    public void setCloseIconSize(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.D(f);
        }
    }

    public void setCloseIconSizeResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.D(imVar.f0.getResources().getDimension(i));
        }
    }

    public void setCloseIconStartPadding(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.E(f);
        }
    }

    public void setCloseIconStartPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.E(imVar.f0.getResources().getDimension(i));
        }
    }

    public void setCloseIconTint(ColorStateList colorStateList) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.F(colorStateList);
        }
    }

    public void setCloseIconTintResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.F(AppCompatResources.getColorStateList(imVar.f0, i));
        }
    }

    public void setCloseIconVisible(int i) {
        setCloseIconVisible(getResources().getBoolean(i));
    }

    @Override // androidx.appcompat.widget.AppCompatCheckBox, android.widget.TextView
    public void setCompoundDrawables(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        if (drawable != null) {
            gi0.i("Please set start drawable using R.attr#chipIcon.");
        } else if (drawable3 == null) {
            super.setCompoundDrawables(drawable, drawable2, drawable3, drawable4);
        } else {
            gi0.i("Please set end drawable using R.attr#closeIcon.");
        }
    }

    @Override // androidx.appcompat.widget.AppCompatCheckBox, android.widget.TextView
    public void setCompoundDrawablesRelative(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        if (drawable != null) {
            gi0.i("Please set start drawable using R.attr#chipIcon.");
        } else if (drawable3 == null) {
            super.setCompoundDrawablesRelative(drawable, drawable2, drawable3, drawable4);
        } else {
            gi0.i("Please set end drawable using R.attr#closeIcon.");
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelativeWithIntrinsicBounds(int i, int i2, int i3, int i4) {
        if (i != 0) {
            gi0.i("Please set start drawable using R.attr#chipIcon.");
        } else if (i3 == 0) {
            super.setCompoundDrawablesRelativeWithIntrinsicBounds(i, i2, i3, i4);
        } else {
            gi0.i("Please set end drawable using R.attr#closeIcon.");
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesWithIntrinsicBounds(int i, int i2, int i3, int i4) {
        if (i != 0) {
            gi0.i("Please set start drawable using R.attr#chipIcon.");
        } else if (i3 == 0) {
            super.setCompoundDrawablesWithIntrinsicBounds(i, i2, i3, i4);
        } else {
            gi0.i("Please set end drawable using R.attr#closeIcon.");
        }
    }

    @Override // android.view.View
    public void setElevation(float f) {
        super.setElevation(f);
        im imVar = this.a;
        if (imVar != null) {
            imVar.setElevation(f);
        }
    }

    @Override // android.widget.TextView
    public void setEllipsize(TextUtils.TruncateAt truncateAt) {
        if (this.a == null) {
            return;
        }
        if (truncateAt == TextUtils.TruncateAt.MARQUEE) {
            gi0.i("Text within a chip are not allowed to scroll.");
            return;
        }
        super.setEllipsize(truncateAt);
        im imVar = this.a;
        if (imVar != null) {
            imVar.D0 = truncateAt;
        }
    }

    public void setEnsureMinTouchTargetSize(boolean z) {
        this.k = z;
        c(this.m);
    }

    @Override // android.widget.TextView
    public void setGravity(int i) {
        if (i != 8388627) {
            Log.w("Chip", "Chip text must be vertically center and start aligned");
        } else {
            super.setGravity(i);
        }
    }

    public void setHideMotionSpec(x11 x11Var) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.W = x11Var;
        }
    }

    public void setHideMotionSpecResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.W = x11.b(imVar.f0, i);
        }
    }

    public void setIconEndPadding(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.H(f);
        }
    }

    public void setIconEndPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.H(imVar.f0.getResources().getDimension(i));
        }
    }

    public void setIconStartPadding(float f) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.I(f);
        }
    }

    public void setIconStartPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.I(imVar.f0.getResources().getDimension(i));
        }
    }

    @Override // defpackage.hx0
    public void setInternalOnCheckedChangeListener(gx0 gx0Var) {
        this.f = gx0Var;
    }

    @Override // android.view.View
    public void setLayoutDirection(int i) {
        if (this.a == null) {
            return;
        }
        super.setLayoutDirection(i);
    }

    @Override // android.widget.TextView
    public void setLines(int i) {
        if (i <= 1) {
            super.setLines(i);
        } else {
            gi0.i("Chip does not support multi-line text");
        }
    }

    @Override // android.widget.TextView
    public void setMaxLines(int i) {
        if (i <= 1) {
            super.setMaxLines(i);
        } else {
            gi0.i("Chip does not support multi-line text");
        }
    }

    @Override // android.widget.TextView
    public void setMaxWidth(int i) {
        super.setMaxWidth(i);
        im imVar = this.a;
        if (imVar != null) {
            imVar.F0 = i;
        }
    }

    @Override // android.widget.TextView
    public void setMinLines(int i) {
        if (i <= 1) {
            super.setMinLines(i);
        } else {
            gi0.i("Chip does not support multi-line text");
        }
    }

    @Override // android.widget.CompoundButton
    public void setOnCheckedChangeListener(CompoundButton.OnCheckedChangeListener onCheckedChangeListener) {
        this.e = onCheckedChangeListener;
    }

    public void setOnCloseIconClickListener(View.OnClickListener onClickListener) {
        this.d = onClickListener;
        d();
    }

    public void setRippleColor(ColorStateList colorStateList) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.J(colorStateList);
        }
        if (this.a.A0) {
            return;
        }
        f();
    }

    public void setRippleColorResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.J(AppCompatResources.getColorStateList(imVar.f0, i));
            if (this.a.A0) {
                return;
            }
            f();
        }
    }

    @Override // defpackage.au1
    public void setShapeAppearanceModel(ShapeAppearanceModel shapeAppearanceModel) {
        this.a.setShapeAppearanceModel(shapeAppearanceModel);
    }

    public void setShowMotionSpec(x11 x11Var) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.V = x11Var;
        }
    }

    public void setShowMotionSpecResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.V = x11.b(imVar.f0, i);
        }
    }

    @Override // android.widget.TextView
    public void setSingleLine(boolean z) {
        if (z) {
            super.setSingleLine(z);
        } else {
            gi0.i("Chip does not support multi-line text");
        }
    }

    @Override // android.widget.TextView
    public void setText(CharSequence charSequence, TextView.BufferType bufferType) {
        im imVar = this.a;
        if (imVar == null) {
            return;
        }
        if (charSequence == null) {
            charSequence = "";
        }
        super.setText(imVar.E0 ? null : charSequence, bufferType);
        im imVar2 = this.a;
        if (imVar2 == null || TextUtils.equals(imVar2.F, charSequence)) {
            return;
        }
        imVar2.F = charSequence;
        imVar2.l0.e = true;
        imVar2.invalidateSelf();
        imVar2.o();
    }

    @Override // android.widget.TextView
    public void setTextAppearance(Context context, int i) {
        super.setTextAppearance(context, i);
        im imVar = this.a;
        if (imVar != null) {
            Context context2 = imVar.f0;
            imVar.l0.c(new k12(context2, i), context2);
        }
        h();
    }

    public void setTextAppearanceResource(int i) {
        setTextAppearance(getContext(), i);
    }

    public void setTextEndPadding(float f) {
        im imVar = this.a;
        if (imVar == null || imVar.b0 == f) {
            return;
        }
        imVar.b0 = f;
        imVar.invalidateSelf();
        imVar.o();
    }

    public void setTextEndPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            float dimension = imVar.f0.getResources().getDimension(i);
            if (imVar.b0 != dimension) {
                imVar.b0 = dimension;
                imVar.invalidateSelf();
                imVar.o();
            }
        }
    }

    @Override // android.widget.TextView
    public void setTextSize(int i, float f) {
        super.setTextSize(i, f);
        im imVar = this.a;
        if (imVar != null) {
            float fApplyDimension = TypedValue.applyDimension(i, f, getResources().getDisplayMetrics());
            s12 s12Var = imVar.l0;
            k12 k12Var = s12Var.g;
            if (k12Var != null) {
                k12Var.b = fApplyDimension;
                s12Var.a.setTextSize(fApplyDimension);
                imVar.onTextSizeChange();
            }
        }
        h();
    }

    public void setTextStartPadding(float f) {
        im imVar = this.a;
        if (imVar == null || imVar.a0 == f) {
            return;
        }
        imVar.a0 = f;
        imVar.invalidateSelf();
        imVar.o();
    }

    public void setTextStartPaddingResource(int i) {
        im imVar = this.a;
        if (imVar != null) {
            float dimension = imVar.f0.getResources().getDimension(i);
            if (imVar.a0 != dimension) {
                imVar.a0 = dimension;
                imVar.invalidateSelf();
                imVar.o();
            }
        }
    }

    public void setCloseIconVisible(boolean z) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.G(z);
        }
        d();
    }

    public void setCheckedIconVisible(boolean z) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.t(z);
        }
    }

    public void setChipIconVisible(boolean z) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.y(z);
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelativeWithIntrinsicBounds(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        if (drawable != null) {
            gi0.i("Please set start drawable using R.attr#chipIcon.");
        } else if (drawable3 == null) {
            super.setCompoundDrawablesRelativeWithIntrinsicBounds(drawable, drawable2, drawable3, drawable4);
        } else {
            gi0.i("Please set end drawable using R.attr#closeIcon.");
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesWithIntrinsicBounds(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        if (drawable != null) {
            gi0.i("Please set left drawable using R.attr#chipIcon.");
        } else if (drawable3 == null) {
            super.setCompoundDrawablesWithIntrinsicBounds(drawable, drawable2, drawable3, drawable4);
        } else {
            gi0.i("Please set right drawable using R.attr#closeIcon.");
        }
    }

    public void setTextAppearance(k12 k12Var) {
        im imVar = this.a;
        if (imVar != null) {
            imVar.l0.c(k12Var, imVar.f0);
        }
        h();
    }

    @Override // android.widget.TextView
    public void setTextAppearance(int i) {
        super.setTextAppearance(i);
        im imVar = this.a;
        if (imVar != null) {
            Context context = imVar.f0;
            imVar.l0.c(new k12(context, i), context);
        }
        h();
    }

    public Chip(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.chipStyle);
    }

    public Chip(Context context) {
        this(context, null);
    }
}
