package defpackage;

import android.R;
import android.content.res.ColorStateList;
import android.graphics.Color;
import android.os.Build;
import android.util.Log;
import android.util.StateSet;
import androidx.core.graphics.ColorUtils;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class bm1 {
    public static final boolean USE_FRAMEWORK_RIPPLE = true;
    public static final int[] a = {R.attr.state_pressed};
    public static final int[] b = {R.attr.state_hovered, R.attr.state_focused};
    public static final int[] c = {R.attr.state_focused};
    public static final int[] d = {R.attr.state_hovered};
    public static final int[] e = {R.attr.state_selected, R.attr.state_pressed};
    public static final int[] f = {R.attr.state_selected, R.attr.state_hovered, R.attr.state_focused};
    public static final int[] g = {R.attr.state_selected, R.attr.state_focused};
    public static final int[] h = {R.attr.state_selected, R.attr.state_hovered};
    public static final int[] i = {R.attr.state_selected};
    public static final int[] j = {R.attr.state_enabled, R.attr.state_pressed};
    public static final String k = bm1.class.getSimpleName();

    public static ColorStateList a(ColorStateList colorStateList) {
        boolean z = USE_FRAMEWORK_RIPPLE;
        int[] iArr = a;
        int[] iArr2 = c;
        int[] iArr3 = e;
        int[] iArr4 = i;
        if (z) {
            return new ColorStateList(new int[][]{iArr4, iArr2, StateSet.NOTHING}, new int[]{b(colorStateList, iArr3), b(colorStateList, iArr2), b(colorStateList, iArr)});
        }
        int[] iArr5 = f;
        int[] iArr6 = g;
        int[] iArr7 = h;
        int[] iArr8 = b;
        int[] iArr9 = d;
        return new ColorStateList(new int[][]{iArr3, iArr5, iArr6, iArr7, iArr4, iArr, iArr8, iArr2, iArr9, StateSet.NOTHING}, new int[]{b(colorStateList, iArr3), b(colorStateList, iArr5), b(colorStateList, iArr6), b(colorStateList, iArr7), 0, b(colorStateList, iArr), b(colorStateList, iArr8), b(colorStateList, iArr2), b(colorStateList, iArr9), 0});
    }

    public static int b(ColorStateList colorStateList, int[] iArr) {
        int colorForState = colorStateList != null ? colorStateList.getColorForState(iArr, colorStateList.getDefaultColor()) : 0;
        return USE_FRAMEWORK_RIPPLE ? ColorUtils.setAlphaComponent(colorForState, Math.min(Color.alpha(colorForState) * 2, p11.ACTION_MASK)) : colorForState;
    }

    public static ColorStateList c(ColorStateList colorStateList) {
        if (colorStateList == null) {
            return ColorStateList.valueOf(0);
        }
        if (Build.VERSION.SDK_INT <= 27 && Color.alpha(colorStateList.getDefaultColor()) == 0 && Color.alpha(colorStateList.getColorForState(j, 0)) != 0) {
            Log.w(k, "Use a non-transparent color for the default color as it will be used to finish ripple animations.");
        }
        return colorStateList;
    }

    public static boolean d(int[] iArr) {
        boolean z = false;
        boolean z2 = false;
        for (int i2 : iArr) {
            if (i2 == 16842910) {
                z = true;
            } else if (i2 == 16842908 || i2 == 16842919 || i2 == 16843623) {
                z2 = true;
            }
        }
        return z && z2;
    }
}
