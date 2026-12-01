package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Typeface;
import android.text.TextPaint;
import android.util.Log;
import android.util.TypedValue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k12 {
    public ColorStateList a;
    public float b;
    public final int c;
    public boolean d = false;
    public Typeface e;
    public final String fontFamily;
    public final boolean hasLetterSpacing;
    public final float letterSpacing;
    public final ColorStateList shadowColor;
    public final float shadowDx;
    public final float shadowDy;
    public final float shadowRadius;
    public final boolean textAllCaps;
    public final ColorStateList textColorHint;
    public final ColorStateList textColorLink;
    public final int textStyle;
    public final int typeface;

    public k12(Context context, int i) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(i, di1.TextAppearance);
        this.b = typedArrayObtainStyledAttributes.getDimension(di1.TextAppearance_android_textSize, qf.HUE_RED);
        this.a = nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_textColor);
        this.textColorHint = nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_textColorHint);
        this.textColorLink = nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_textColorLink);
        this.textStyle = typedArrayObtainStyledAttributes.getInt(di1.TextAppearance_android_textStyle, 0);
        this.typeface = typedArrayObtainStyledAttributes.getInt(di1.TextAppearance_android_typeface, 1);
        int i2 = di1.TextAppearance_fontFamily;
        i2 = typedArrayObtainStyledAttributes.hasValue(i2) ? i2 : di1.TextAppearance_android_fontFamily;
        this.c = typedArrayObtainStyledAttributes.getResourceId(i2, 0);
        this.fontFamily = typedArrayObtainStyledAttributes.getString(i2);
        this.textAllCaps = typedArrayObtainStyledAttributes.getBoolean(di1.TextAppearance_textAllCaps, false);
        this.shadowColor = nx0.b(context, typedArrayObtainStyledAttributes, di1.TextAppearance_android_shadowColor);
        this.shadowDx = typedArrayObtainStyledAttributes.getFloat(di1.TextAppearance_android_shadowDx, qf.HUE_RED);
        this.shadowDy = typedArrayObtainStyledAttributes.getFloat(di1.TextAppearance_android_shadowDy, qf.HUE_RED);
        this.shadowRadius = typedArrayObtainStyledAttributes.getFloat(di1.TextAppearance_android_shadowRadius, qf.HUE_RED);
        typedArrayObtainStyledAttributes.recycle();
        TypedArray typedArrayObtainStyledAttributes2 = context.obtainStyledAttributes(i, di1.MaterialTextAppearance);
        int i3 = di1.MaterialTextAppearance_android_letterSpacing;
        this.hasLetterSpacing = typedArrayObtainStyledAttributes2.hasValue(i3);
        this.letterSpacing = typedArrayObtainStyledAttributes2.getFloat(i3, qf.HUE_RED);
        typedArrayObtainStyledAttributes2.recycle();
    }

    public final void a() {
        Typeface typeface;
        String str;
        Typeface typefaceCreate = this.e;
        if (typefaceCreate == null && (str = this.fontFamily) != null) {
            typefaceCreate = Typeface.create(str, this.textStyle);
            this.e = typefaceCreate;
        }
        if (typefaceCreate == null) {
            int i = this.typeface;
            if (i == 1) {
                typeface = Typeface.SANS_SERIF;
                this.e = typeface;
            } else if (i == 2) {
                typeface = Typeface.SERIF;
                this.e = typeface;
            } else if (i != 3) {
                typeface = Typeface.DEFAULT;
                this.e = typeface;
            } else {
                typeface = Typeface.MONOSPACE;
                this.e = typeface;
            }
            this.e = Typeface.create(typeface, this.textStyle);
        }
    }

    public final Typeface b(Context context) {
        if (this.d) {
            return this.e;
        }
        if (!context.isRestricted()) {
            try {
                Typeface typefaceB = nl1.b(context, this.c);
                this.e = typefaceB;
                if (typefaceB != null) {
                    this.e = Typeface.create(typefaceB, this.textStyle);
                }
            } catch (Resources.NotFoundException | UnsupportedOperationException unused) {
            } catch (Exception e) {
                Log.d("TextAppearance", "Error loading font " + this.fontFamily, e);
            }
        }
        a();
        this.d = true;
        return this.e;
    }

    public final void c(Context context, l12 l12Var) {
        if (d(context)) {
            b(context);
        } else {
            a();
        }
        int i = this.c;
        if (i == 0) {
            this.d = true;
        }
        if (this.d) {
            l12Var.b(this.e, true);
            return;
        }
        try {
            i12 i12Var = new i12(this, l12Var);
            ThreadLocal threadLocal = nl1.a;
            if (context.isRestricted()) {
                i12Var.a(-4);
            } else {
                nl1.c(context, i, new TypedValue(), 0, i12Var, false, false);
            }
        } catch (Resources.NotFoundException unused) {
            this.d = true;
            l12Var.a(1);
        } catch (Exception e) {
            Log.d("TextAppearance", "Error loading font " + this.fontFamily, e);
            this.d = true;
            l12Var.a(-3);
        }
    }

    public final boolean d(Context context) {
        Typeface typefaceC = null;
        int i = this.c;
        if (i != 0) {
            ThreadLocal threadLocal = nl1.a;
            if (!context.isRestricted()) {
                typefaceC = nl1.c(context, i, new TypedValue(), 0, null, false, true);
            }
        }
        return typefaceC != null;
    }

    public final void e(Context context, TextPaint textPaint, l12 l12Var) {
        f(context, textPaint, l12Var);
        ColorStateList colorStateList = this.a;
        textPaint.setColor(colorStateList != null ? colorStateList.getColorForState(textPaint.drawableState, colorStateList.getDefaultColor()) : -16777216);
        float f = this.shadowRadius;
        float f2 = this.shadowDx;
        float f3 = this.shadowDy;
        ColorStateList colorStateList2 = this.shadowColor;
        textPaint.setShadowLayer(f, f2, f3, colorStateList2 != null ? colorStateList2.getColorForState(textPaint.drawableState, colorStateList2.getDefaultColor()) : 0);
    }

    public final void f(Context context, TextPaint textPaint, l12 l12Var) {
        if (d(context)) {
            g(context, textPaint, b(context));
            return;
        }
        a();
        g(context, textPaint, this.e);
        c(context, new j12(this, context, textPaint, l12Var));
    }

    public final void g(Context context, TextPaint textPaint, Typeface typeface) {
        Typeface typefaceA = p72.a(context.getResources().getConfiguration(), typeface);
        if (typefaceA != null) {
            typeface = typefaceA;
        }
        textPaint.setTypeface(typeface);
        int i = this.textStyle & (~typeface.getStyle());
        textPaint.setFakeBoldText((i & 1) != 0);
        textPaint.setTextSkewX((i & 2) != 0 ? -0.25f : qf.HUE_RED);
        textPaint.setTextSize(this.b);
        if (this.hasLetterSpacing) {
            textPaint.setLetterSpacing(this.letterSpacing);
        }
    }
}
