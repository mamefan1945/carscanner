package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Typeface;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.util.TypedValue;
import androidx.appcompat.content.res.AppCompatResources;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a32 {
    public final Context a;
    public final TypedArray b;
    public TypedValue c;

    public a32(Context context, TypedArray typedArray) {
        this.a = context;
        this.b = typedArray;
    }

    public static a32 e(Context context, AttributeSet attributeSet, int[] iArr) {
        return new a32(context, context.obtainStyledAttributes(attributeSet, iArr));
    }

    public static a32 f(Context context, AttributeSet attributeSet, int[] iArr, int i) {
        return new a32(context, context.obtainStyledAttributes(attributeSet, iArr, i, 0));
    }

    public final ColorStateList a(int i) {
        int resourceId;
        ColorStateList colorStateList;
        TypedArray typedArray = this.b;
        return (!typedArray.hasValue(i) || (resourceId = typedArray.getResourceId(i, 0)) == 0 || (colorStateList = AppCompatResources.getColorStateList(this.a, resourceId)) == null) ? typedArray.getColorStateList(i) : colorStateList;
    }

    public final Drawable b(int i) {
        int resourceId;
        TypedArray typedArray = this.b;
        return (!typedArray.hasValue(i) || (resourceId = typedArray.getResourceId(i, 0)) == 0) ? typedArray.getDrawable(i) : AppCompatResources.getDrawable(this.a, resourceId);
    }

    public final Drawable c(int i) {
        int resourceId;
        Drawable drawableG;
        if (!this.b.hasValue(i) || (resourceId = this.b.getResourceId(i, 0)) == 0) {
            return null;
        }
        z8 z8VarA = z8.a();
        Context context = this.a;
        synchronized (z8VarA) {
            drawableG = z8VarA.a.g(context, resourceId, true);
        }
        return drawableG;
    }

    public final Typeface d(int i, int i2, y9 y9Var) {
        int resourceId = this.b.getResourceId(i, 0);
        if (resourceId == 0) {
            return null;
        }
        TypedValue typedValue = this.c;
        if (typedValue == null) {
            typedValue = new TypedValue();
            this.c = typedValue;
        }
        TypedValue typedValue2 = typedValue;
        ThreadLocal threadLocal = nl1.a;
        Context context = this.a;
        if (context.isRestricted()) {
            return null;
        }
        return nl1.c(context, resourceId, typedValue2, i2, y9Var, true, false);
    }

    public final void g() {
        this.b.recycle();
    }
}
