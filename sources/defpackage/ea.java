package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.Typeface;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.text.TextUtils;
import android.text.method.PasswordTransformationMethod;
import android.util.AttributeSet;
import android.util.DisplayMetrics;
import android.util.TypedValue;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputConnection;
import android.widget.TextView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.core.view.ViewCompat;
import androidx.core.widget.TextViewCompat;
import java.lang.ref.WeakReference;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ea {
    public final TextView a;
    public y22 b;
    public y22 c;
    public y22 d;
    public y22 e;
    public y22 f;
    public y22 g;
    public y22 h;
    public final ma i;
    public int j = 0;
    public int k = -1;
    public Typeface l;
    public boolean m;

    public ea(TextView textView) {
        this.a = textView;
        this.i = new ma(textView);
    }

    public static y22 c(Context context, z8 z8Var, int i) {
        ColorStateList colorStateListI;
        synchronized (z8Var) {
            colorStateListI = z8Var.a.i(context, i);
        }
        if (colorStateListI == null) {
            return null;
        }
        y22 y22Var = new y22();
        y22Var.mHasTintList = true;
        y22Var.mTintList = colorStateListI;
        return y22Var;
    }

    public static void h(EditorInfo editorInfo, InputConnection inputConnection, TextView textView) {
        int i = Build.VERSION.SDK_INT;
        if (i >= 30 || inputConnection == null) {
            return;
        }
        CharSequence text = textView.getText();
        if (i >= 30) {
            x0.m(editorInfo, text);
            return;
        }
        text.getClass();
        if (i >= 30) {
            x0.m(editorInfo, text);
            return;
        }
        int i2 = editorInfo.initialSelStart;
        int i3 = editorInfo.initialSelEnd;
        int i4 = i2 > i3 ? i3 : i2;
        if (i2 <= i3) {
            i2 = i3;
        }
        int length = text.length();
        if (i4 < 0 || i2 > length) {
            f30.a(editorInfo, null, 0, 0);
            return;
        }
        int i5 = editorInfo.inputType & 4095;
        if (i5 == 129 || i5 == 225 || i5 == 18) {
            f30.a(editorInfo, null, 0, 0);
            return;
        }
        if (length <= 2048) {
            f30.a(editorInfo, text, i4, i2);
            return;
        }
        int i6 = i2 - i4;
        int i7 = i6 > 1024 ? 0 : i6;
        int i8 = 2048 - i7;
        int iMin = Math.min(text.length() - i2, i8 - Math.min(i4, (int) (((double) i8) * 0.8d)));
        int iMin2 = Math.min(i4, i8 - iMin);
        int i9 = i4 - iMin2;
        if (Character.isLowSurrogate(text.charAt(i9))) {
            i9++;
            iMin2--;
        }
        if (Character.isHighSurrogate(text.charAt((i2 + iMin) - 1))) {
            iMin--;
        }
        int i10 = iMin2 + i7;
        f30.a(editorInfo, i7 != i6 ? TextUtils.concat(text.subSequence(i9, i9 + iMin2), text.subSequence(i2, iMin + i2)) : text.subSequence(i9, i10 + iMin + i9), iMin2, i10);
    }

    public final void a(Drawable drawable, y22 y22Var) {
        if (drawable == null || y22Var == null) {
            return;
        }
        int[] drawableState = this.a.getDrawableState();
        PorterDuff.Mode mode = z8.b;
        hl1.o(drawable, y22Var, drawableState);
    }

    public final void b() {
        y22 y22Var = this.b;
        TextView textView = this.a;
        if (y22Var != null || this.c != null || this.d != null || this.e != null) {
            Drawable[] compoundDrawables = textView.getCompoundDrawables();
            a(compoundDrawables[0], this.b);
            a(compoundDrawables[1], this.c);
            a(compoundDrawables[2], this.d);
            a(compoundDrawables[3], this.e);
        }
        if (this.f == null && this.g == null) {
            return;
        }
        Drawable[] compoundDrawablesRelative = textView.getCompoundDrawablesRelative();
        a(compoundDrawablesRelative[0], this.f);
        a(compoundDrawablesRelative[2], this.g);
    }

    public final ColorStateList d() {
        y22 y22Var = this.h;
        if (y22Var != null) {
            return y22Var.mTintList;
        }
        return null;
    }

    public final PorterDuff.Mode e() {
        y22 y22Var = this.h;
        if (y22Var != null) {
            return y22Var.mTintMode;
        }
        return null;
    }

    /* JADX WARN: Code duplicated, block: B:230:0x03b3  */
    /* JADX WARN: Code duplicated, block: B:232:0x03b8  */
    /* JADX WARN: Code duplicated, block: B:235:0x03bf A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:236:0x03c1  */
    /* JADX WARN: Code duplicated, block: B:238:0x03c6  */
    /* JADX WARN: Code duplicated, block: B:241:? A[RETURN, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:27:0x00c6  */
    /* JADX WARN: Code duplicated, block: B:37:0x00ea  */
    public final void f(AttributeSet attributeSet, int i) {
        boolean z;
        boolean z2;
        String string;
        String string2;
        int i2;
        int i3;
        float dimensionPixelSize;
        int i4;
        ColorStateList colorStateList;
        int resourceId;
        int resourceId2;
        TextView textView = this.a;
        Context context = textView.getContext();
        z8 z8VarA = z8.a();
        int[] iArr = ni1.AppCompatTextHelper;
        a32 a32VarF = a32.f(context, attributeSet, iArr, i);
        ViewCompat.saveAttributeDataForStyleable(textView, textView.getContext(), iArr, attributeSet, a32VarF.b, i, 0);
        int i5 = ni1.AppCompatTextHelper_android_textAppearance;
        TypedArray typedArray = a32VarF.b;
        int resourceId3 = typedArray.getResourceId(i5, -1);
        int i6 = ni1.AppCompatTextHelper_android_drawableLeft;
        if (typedArray.hasValue(i6)) {
            this.b = c(context, z8VarA, typedArray.getResourceId(i6, 0));
        }
        int i7 = ni1.AppCompatTextHelper_android_drawableTop;
        if (typedArray.hasValue(i7)) {
            this.c = c(context, z8VarA, typedArray.getResourceId(i7, 0));
        }
        int i8 = ni1.AppCompatTextHelper_android_drawableRight;
        if (typedArray.hasValue(i8)) {
            this.d = c(context, z8VarA, typedArray.getResourceId(i8, 0));
        }
        int i9 = ni1.AppCompatTextHelper_android_drawableBottom;
        if (typedArray.hasValue(i9)) {
            this.e = c(context, z8VarA, typedArray.getResourceId(i9, 0));
        }
        int i10 = ni1.AppCompatTextHelper_android_drawableStart;
        if (typedArray.hasValue(i10)) {
            this.f = c(context, z8VarA, typedArray.getResourceId(i10, 0));
        }
        int i11 = ni1.AppCompatTextHelper_android_drawableEnd;
        if (typedArray.hasValue(i11)) {
            this.g = c(context, z8VarA, typedArray.getResourceId(i11, 0));
        }
        a32VarF.g();
        boolean z3 = textView.getTransformationMethod() instanceof PasswordTransformationMethod;
        if (resourceId3 != -1) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(resourceId3, ni1.TextAppearance);
            a32 a32Var = new a32(context, typedArrayObtainStyledAttributes);
            if (z3) {
                z = false;
                z2 = false;
            } else {
                int i12 = ni1.TextAppearance_textAllCaps;
                if (typedArrayObtainStyledAttributes.hasValue(i12)) {
                    z = typedArrayObtainStyledAttributes.getBoolean(i12, false);
                    z2 = true;
                } else {
                    z = false;
                    z2 = false;
                }
            }
            n(context, a32Var);
            int i13 = ni1.TextAppearance_textLocale;
            string2 = typedArrayObtainStyledAttributes.hasValue(i13) ? typedArrayObtainStyledAttributes.getString(i13) : null;
            if (Build.VERSION.SDK_INT >= 26) {
                int i14 = ni1.TextAppearance_fontVariationSettings;
                if (typedArrayObtainStyledAttributes.hasValue(i14)) {
                    string = typedArrayObtainStyledAttributes.getString(i14);
                } else {
                    string = null;
                }
            } else {
                string = null;
            }
            a32Var.g();
        } else {
            z = false;
            z2 = false;
            string = null;
            string2 = null;
        }
        TypedArray typedArrayObtainStyledAttributes2 = context.obtainStyledAttributes(attributeSet, ni1.TextAppearance, i, 0);
        a32 a32Var2 = new a32(context, typedArrayObtainStyledAttributes2);
        if (!z3) {
            int i15 = ni1.TextAppearance_textAllCaps;
            if (typedArrayObtainStyledAttributes2.hasValue(i15)) {
                z = typedArrayObtainStyledAttributes2.getBoolean(i15, false);
                z2 = true;
            }
        }
        int i16 = ni1.TextAppearance_textLocale;
        if (typedArrayObtainStyledAttributes2.hasValue(i16)) {
            string2 = typedArrayObtainStyledAttributes2.getString(i16);
        }
        int i17 = Build.VERSION.SDK_INT;
        if (i17 >= 26) {
            int i18 = ni1.TextAppearance_fontVariationSettings;
            if (typedArrayObtainStyledAttributes2.hasValue(i18)) {
                string = typedArrayObtainStyledAttributes2.getString(i18);
            }
        }
        if (i17 >= 28) {
            int i19 = ni1.TextAppearance_android_textSize;
            if (typedArrayObtainStyledAttributes2.hasValue(i19) && typedArrayObtainStyledAttributes2.getDimensionPixelSize(i19, -1) == 0) {
                textView.setTextSize(0, qf.HUE_RED);
            }
        }
        n(context, a32Var2);
        a32Var2.g();
        if (!z3 && z2) {
            textView.setAllCaps(z);
        }
        Typeface typeface = this.l;
        if (typeface != null) {
            if (this.k == -1) {
                textView.setTypeface(typeface, this.j);
            } else {
                textView.setTypeface(typeface);
            }
        }
        if (string != null) {
            ca.d(textView, string);
        }
        if (string2 == null) {
            i2 = 0;
        } else if (i17 >= 24) {
            ba.b(textView, ba.a(string2));
            i2 = 0;
        } else {
            i2 = 0;
            textView.setTextLocale(aa.a(string2.split(",")[0]));
        }
        ma maVar = this.i;
        Context context2 = maVar.j;
        int[] iArr2 = ni1.AppCompatTextView;
        TypedArray typedArrayObtainStyledAttributes3 = context2.obtainStyledAttributes(attributeSet, iArr2, i, i2);
        TextView textView2 = maVar.i;
        ViewCompat.saveAttributeDataForStyleable(textView2, textView2.getContext(), iArr2, attributeSet, typedArrayObtainStyledAttributes3, i, 0);
        int i20 = ni1.AppCompatTextView_autoSizeTextType;
        if (typedArrayObtainStyledAttributes3.hasValue(i20)) {
            maVar.a = typedArrayObtainStyledAttributes3.getInt(i20, i2);
        }
        int i21 = ni1.AppCompatTextView_autoSizeStepGranularity;
        float dimension = typedArrayObtainStyledAttributes3.hasValue(i21) ? typedArrayObtainStyledAttributes3.getDimension(i21, -1.0f) : -1.0f;
        int i22 = ni1.AppCompatTextView_autoSizeMinTextSize;
        float dimension2 = typedArrayObtainStyledAttributes3.hasValue(i22) ? typedArrayObtainStyledAttributes3.getDimension(i22, -1.0f) : -1.0f;
        int i23 = ni1.AppCompatTextView_autoSizeMaxTextSize;
        float dimension3 = typedArrayObtainStyledAttributes3.hasValue(i23) ? typedArrayObtainStyledAttributes3.getDimension(i23, -1.0f) : -1.0f;
        int i24 = ni1.AppCompatTextView_autoSizePresetSizes;
        if (typedArrayObtainStyledAttributes3.hasValue(i24) && (resourceId2 = typedArrayObtainStyledAttributes3.getResourceId(i24, 0)) > 0) {
            TypedArray typedArrayObtainTypedArray = typedArrayObtainStyledAttributes3.getResources().obtainTypedArray(resourceId2);
            int length = typedArrayObtainTypedArray.length();
            int[] iArr3 = new int[length];
            if (length > 0) {
                for (int i25 = 0; i25 < length; i25++) {
                    iArr3[i25] = typedArrayObtainTypedArray.getDimensionPixelSize(i25, -1);
                }
                maVar.f = ma.b(iArr3);
                maVar.i();
            }
            typedArrayObtainTypedArray.recycle();
        }
        typedArrayObtainStyledAttributes3.recycle();
        if (!maVar.j()) {
            maVar.a = 0;
        } else if (maVar.a == 1) {
            if (!maVar.g) {
                DisplayMetrics displayMetrics = context2.getResources().getDisplayMetrics();
                if (dimension2 == -1.0f) {
                    dimension2 = TypedValue.applyDimension(2, 12.0f, displayMetrics);
                }
                if (dimension3 == -1.0f) {
                    dimension3 = TypedValue.applyDimension(2, 112.0f, displayMetrics);
                }
                if (dimension == -1.0f) {
                    dimension = 1.0f;
                }
                maVar.k(dimension2, dimension3, dimension);
            }
            maVar.h();
        }
        if (wd2.c && maVar.a != 0) {
            int[] iArr4 = maVar.f;
            if (iArr4.length > 0) {
                if (ca.a(textView) != -1.0f) {
                    ca.b(textView, Math.round(maVar.d), Math.round(maVar.e), Math.round(maVar.c), 0);
                } else {
                    ca.c(textView, iArr4, 0);
                }
            }
        }
        TypedArray typedArrayObtainStyledAttributes4 = context.obtainStyledAttributes(attributeSet, ni1.AppCompatTextView);
        int resourceId4 = typedArrayObtainStyledAttributes4.getResourceId(ni1.AppCompatTextView_drawableLeftCompat, -1);
        Drawable drawableB = resourceId4 != -1 ? z8VarA.b(context, resourceId4) : null;
        int resourceId5 = typedArrayObtainStyledAttributes4.getResourceId(ni1.AppCompatTextView_drawableTopCompat, -1);
        Drawable drawableB2 = resourceId5 != -1 ? z8VarA.b(context, resourceId5) : null;
        int resourceId6 = typedArrayObtainStyledAttributes4.getResourceId(ni1.AppCompatTextView_drawableRightCompat, -1);
        Drawable drawableB3 = resourceId6 != -1 ? z8VarA.b(context, resourceId6) : null;
        int resourceId7 = typedArrayObtainStyledAttributes4.getResourceId(ni1.AppCompatTextView_drawableBottomCompat, -1);
        Drawable drawableB4 = resourceId7 != -1 ? z8VarA.b(context, resourceId7) : null;
        int resourceId8 = typedArrayObtainStyledAttributes4.getResourceId(ni1.AppCompatTextView_drawableStartCompat, -1);
        Drawable drawableB5 = resourceId8 != -1 ? z8VarA.b(context, resourceId8) : null;
        int resourceId9 = typedArrayObtainStyledAttributes4.getResourceId(ni1.AppCompatTextView_drawableEndCompat, -1);
        Drawable drawableB6 = resourceId9 != -1 ? z8VarA.b(context, resourceId9) : null;
        if (drawableB5 != null || drawableB6 != null) {
            Drawable[] compoundDrawablesRelative = textView.getCompoundDrawablesRelative();
            if (drawableB5 == null) {
                drawableB5 = compoundDrawablesRelative[0];
            }
            if (drawableB2 == null) {
                drawableB2 = compoundDrawablesRelative[1];
            }
            if (drawableB6 == null) {
                drawableB6 = compoundDrawablesRelative[2];
            }
            if (drawableB4 == null) {
                drawableB4 = compoundDrawablesRelative[3];
            }
            textView.setCompoundDrawablesRelativeWithIntrinsicBounds(drawableB5, drawableB2, drawableB6, drawableB4);
        } else if (drawableB != null || drawableB2 != null || drawableB3 != null || drawableB4 != null) {
            Drawable[] compoundDrawablesRelative2 = textView.getCompoundDrawablesRelative();
            Drawable drawable = compoundDrawablesRelative2[0];
            if (drawable == null && compoundDrawablesRelative2[2] == null) {
                Drawable[] compoundDrawables = textView.getCompoundDrawables();
                if (drawableB == null) {
                    drawableB = compoundDrawables[0];
                }
                if (drawableB2 == null) {
                    drawableB2 = compoundDrawables[1];
                }
                if (drawableB3 == null) {
                    drawableB3 = compoundDrawables[2];
                }
                if (drawableB4 == null) {
                    drawableB4 = compoundDrawables[3];
                }
                textView.setCompoundDrawablesWithIntrinsicBounds(drawableB, drawableB2, drawableB3, drawableB4);
            } else {
                if (drawableB2 == null) {
                    drawableB2 = compoundDrawablesRelative2[1];
                }
                if (drawableB4 == null) {
                    drawableB4 = compoundDrawablesRelative2[3];
                }
                textView.setCompoundDrawablesRelativeWithIntrinsicBounds(drawable, drawableB2, compoundDrawablesRelative2[2], drawableB4);
            }
        }
        int i26 = ni1.AppCompatTextView_drawableTint;
        if (typedArrayObtainStyledAttributes4.hasValue(i26)) {
            if (!typedArrayObtainStyledAttributes4.hasValue(i26) || (resourceId = typedArrayObtainStyledAttributes4.getResourceId(i26, 0)) == 0 || (colorStateList = AppCompatResources.getColorStateList(context, resourceId)) == null) {
                colorStateList = typedArrayObtainStyledAttributes4.getColorStateList(i26);
            }
            TextViewCompat.setCompoundDrawableTintList(textView, colorStateList);
        }
        int i27 = ni1.AppCompatTextView_drawableTintMode;
        if (typedArrayObtainStyledAttributes4.hasValue(i27)) {
            TextViewCompat.setCompoundDrawableTintMode(textView, v00.c(typedArrayObtainStyledAttributes4.getInt(i27, -1), null));
        }
        int dimensionPixelSize2 = typedArrayObtainStyledAttributes4.getDimensionPixelSize(ni1.AppCompatTextView_firstBaselineToTopHeight, -1);
        int dimensionPixelSize3 = typedArrayObtainStyledAttributes4.getDimensionPixelSize(ni1.AppCompatTextView_lastBaselineToBottomHeight, -1);
        int i28 = ni1.AppCompatTextView_lineHeight;
        if (typedArrayObtainStyledAttributes4.hasValue(i28)) {
            TypedValue typedValuePeekValue = typedArrayObtainStyledAttributes4.peekValue(i28);
            if (typedValuePeekValue == null || typedValuePeekValue.type != 5) {
                i3 = -1;
                dimensionPixelSize = typedArrayObtainStyledAttributes4.getDimensionPixelSize(i28, -1);
            } else {
                int i29 = typedValuePeekValue.data;
                int i30 = i29 & 15;
                dimensionPixelSize = TypedValue.complexToFloat(i29);
                i4 = i30;
                i3 = -1;
            }
            typedArrayObtainStyledAttributes4.recycle();
            if (dimensionPixelSize2 != i3) {
                TextViewCompat.setFirstBaselineToTopHeight(textView, dimensionPixelSize2);
            }
            if (dimensionPixelSize3 != i3) {
                TextViewCompat.setLastBaselineToBottomHeight(textView, dimensionPixelSize3);
            }
            if (dimensionPixelSize != -1.0f) {
                if (i4 == i3) {
                    TextViewCompat.setLineHeight(textView, (int) dimensionPixelSize);
                } else {
                    TextViewCompat.setLineHeight(textView, i4, dimensionPixelSize);
                }
            }
        }
        i3 = -1;
        dimensionPixelSize = -1.0f;
        i4 = i3;
        typedArrayObtainStyledAttributes4.recycle();
        if (dimensionPixelSize2 != i3) {
            TextViewCompat.setFirstBaselineToTopHeight(textView, dimensionPixelSize2);
        }
        if (dimensionPixelSize3 != i3) {
            TextViewCompat.setLastBaselineToBottomHeight(textView, dimensionPixelSize3);
        }
        if (dimensionPixelSize != -1.0f) {
            if (i4 == i3) {
                TextViewCompat.setLineHeight(textView, (int) dimensionPixelSize);
            } else {
                TextViewCompat.setLineHeight(textView, i4, dimensionPixelSize);
            }
        }
    }

    public final void g(Context context, int i) {
        String string;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(i, ni1.TextAppearance);
        a32 a32Var = new a32(context, typedArrayObtainStyledAttributes);
        int i2 = ni1.TextAppearance_textAllCaps;
        boolean zHasValue = typedArrayObtainStyledAttributes.hasValue(i2);
        TextView textView = this.a;
        if (zHasValue) {
            textView.setAllCaps(typedArrayObtainStyledAttributes.getBoolean(i2, false));
        }
        int i3 = ni1.TextAppearance_android_textSize;
        if (typedArrayObtainStyledAttributes.hasValue(i3) && typedArrayObtainStyledAttributes.getDimensionPixelSize(i3, -1) == 0) {
            textView.setTextSize(0, qf.HUE_RED);
        }
        n(context, a32Var);
        if (Build.VERSION.SDK_INT >= 26) {
            int i4 = ni1.TextAppearance_fontVariationSettings;
            if (typedArrayObtainStyledAttributes.hasValue(i4) && (string = typedArrayObtainStyledAttributes.getString(i4)) != null) {
                ca.d(textView, string);
            }
        }
        a32Var.g();
        Typeface typeface = this.l;
        if (typeface != null) {
            textView.setTypeface(typeface, this.j);
        }
    }

    public final void i(int i, int i2, int i3, int i4) {
        ma maVar = this.i;
        if (maVar.j()) {
            DisplayMetrics displayMetrics = maVar.j.getResources().getDisplayMetrics();
            maVar.k(TypedValue.applyDimension(i4, i, displayMetrics), TypedValue.applyDimension(i4, i2, displayMetrics), TypedValue.applyDimension(i4, i3, displayMetrics));
            if (maVar.h()) {
                maVar.a();
            }
        }
    }

    public final void j(int[] iArr, int i) {
        ma maVar = this.i;
        if (maVar.j()) {
            int length = iArr.length;
            if (length > 0) {
                int[] iArrCopyOf = new int[length];
                if (i == 0) {
                    iArrCopyOf = Arrays.copyOf(iArr, length);
                } else {
                    DisplayMetrics displayMetrics = maVar.j.getResources().getDisplayMetrics();
                    for (int i2 = 0; i2 < length; i2++) {
                        iArrCopyOf[i2] = Math.round(TypedValue.applyDimension(i, iArr[i2], displayMetrics));
                    }
                }
                maVar.f = ma.b(iArrCopyOf);
                if (!maVar.i()) {
                    cs.a(Arrays.toString(iArr), "None of the preset sizes is valid: ");
                    return;
                }
            } else {
                maVar.g = false;
            }
            if (maVar.h()) {
                maVar.a();
            }
        }
    }

    public final void k(int i) {
        ma maVar = this.i;
        if (maVar.j()) {
            if (i == 0) {
                maVar.a = 0;
                maVar.d = -1.0f;
                maVar.e = -1.0f;
                maVar.c = -1.0f;
                maVar.f = new int[0];
                maVar.b = false;
                return;
            }
            if (i != 1) {
                jj1.h(b2.j(i, "Unknown auto-size text type: "));
                return;
            }
            DisplayMetrics displayMetrics = maVar.j.getResources().getDisplayMetrics();
            maVar.k(TypedValue.applyDimension(2, 12.0f, displayMetrics), TypedValue.applyDimension(2, 112.0f, displayMetrics), 1.0f);
            if (maVar.h()) {
                maVar.a();
            }
        }
    }

    public final void l(ColorStateList colorStateList) {
        y22 y22Var = this.h;
        if (y22Var == null) {
            y22Var = new y22();
            this.h = y22Var;
        }
        y22 y22Var2 = y22Var;
        y22Var.mTintList = colorStateList;
        y22Var.mHasTintList = colorStateList != null;
        this.b = y22Var2;
        this.c = y22Var2;
        this.d = y22Var2;
        this.e = y22Var2;
        this.f = y22Var2;
        this.g = y22Var2;
    }

    public final void m(PorterDuff.Mode mode) {
        y22 y22Var = this.h;
        if (y22Var == null) {
            y22Var = new y22();
            this.h = y22Var;
        }
        y22 y22Var2 = y22Var;
        y22Var.mTintMode = mode;
        y22Var.mHasTintMode = mode != null;
        this.b = y22Var2;
        this.c = y22Var2;
        this.d = y22Var2;
        this.e = y22Var2;
        this.f = y22Var2;
        this.g = y22Var2;
    }

    public final void n(Context context, a32 a32Var) {
        String string;
        int i = ni1.TextAppearance_android_textStyle;
        int i2 = this.j;
        TypedArray typedArray = a32Var.b;
        this.j = typedArray.getInt(i, i2);
        int i3 = Build.VERSION.SDK_INT;
        if (i3 >= 28) {
            int i4 = typedArray.getInt(ni1.TextAppearance_android_textFontWeight, -1);
            this.k = i4;
            if (i4 != -1) {
                this.j &= 2;
            }
        }
        int i5 = ni1.TextAppearance_android_fontFamily;
        if (!typedArray.hasValue(i5) && !typedArray.hasValue(ni1.TextAppearance_fontFamily)) {
            int i6 = ni1.TextAppearance_android_typeface;
            if (typedArray.hasValue(i6)) {
                this.m = false;
                int i7 = typedArray.getInt(i6, 1);
                if (i7 == 1) {
                    this.l = Typeface.SANS_SERIF;
                    return;
                } else if (i7 == 2) {
                    this.l = Typeface.SERIF;
                    return;
                } else {
                    if (i7 != 3) {
                        return;
                    }
                    this.l = Typeface.MONOSPACE;
                    return;
                }
            }
            return;
        }
        this.l = null;
        int i8 = ni1.TextAppearance_fontFamily;
        if (typedArray.hasValue(i8)) {
            i5 = i8;
        }
        int i9 = this.k;
        int i10 = this.j;
        if (!context.isRestricted()) {
            try {
                Typeface typefaceD = a32Var.d(i5, this.j, new y9(this, i9, i10, new WeakReference(this.a)));
                if (typefaceD != null) {
                    if (i3 < 28 || this.k == -1) {
                        this.l = typefaceD;
                    } else {
                        this.l = da.a(Typeface.create(typefaceD, 0), this.k, (this.j & 2) != 0);
                    }
                }
                this.m = this.l == null;
            } catch (Resources.NotFoundException | UnsupportedOperationException unused) {
            }
        }
        if (this.l != null || (string = typedArray.getString(i5)) == null) {
            return;
        }
        if (Build.VERSION.SDK_INT < 28 || this.k == -1) {
            this.l = Typeface.create(string, this.j);
        } else {
            this.l = da.a(Typeface.create(string, 0), this.k, (this.j & 2) != 0);
        }
    }
}
