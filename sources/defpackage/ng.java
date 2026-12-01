package defpackage;

import android.view.View;
import android.view.ViewGroup;
import androidx.core.graphics.Insets;
import androidx.core.view.WindowInsetsCompat;
import com.google.android.material.bottomsheet.BottomSheetBehavior;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ng implements sd2 {
    public final /* synthetic */ boolean a;
    public final /* synthetic */ BottomSheetBehavior b;

    public ng(BottomSheetBehavior bottomSheetBehavior, boolean z) {
        this.b = bottomSheetBehavior;
        this.a = z;
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0066  */
    /* JADX WARN: Code duplicated, block: B:33:0x0081  */
    @Override // defpackage.sd2
    public final WindowInsetsCompat a(View view, WindowInsetsCompat windowInsetsCompat, td2 td2Var) {
        boolean z;
        Insets insets = windowInsetsCompat.getInsets(WindowInsetsCompat.Type.systemBars());
        Insets insets2 = windowInsetsCompat.getInsets(WindowInsetsCompat.Type.mandatorySystemGestures());
        int i = insets.top;
        BottomSheetBehavior bottomSheetBehavior = this.b;
        bottomSheetBehavior.x = i;
        boolean zF = vd2.f(view);
        int paddingBottom = view.getPaddingBottom();
        int paddingLeft = view.getPaddingLeft();
        int paddingRight = view.getPaddingRight();
        boolean z2 = bottomSheetBehavior.p;
        if (z2) {
            int systemWindowInsetBottom = windowInsetsCompat.getSystemWindowInsetBottom();
            bottomSheetBehavior.w = systemWindowInsetBottom;
            paddingBottom = systemWindowInsetBottom + td2Var.bottom;
        }
        if (bottomSheetBehavior.q) {
            paddingLeft = (zF ? td2Var.end : td2Var.start) + insets.left;
        }
        if (bottomSheetBehavior.r) {
            paddingRight = (zF ? td2Var.start : td2Var.end) + insets.right;
        }
        ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) view.getLayoutParams();
        boolean z3 = true;
        if (bottomSheetBehavior.t) {
            int i2 = marginLayoutParams.leftMargin;
            int i3 = insets.left;
            if (i2 != i3) {
                marginLayoutParams.leftMargin = i3;
                z = true;
            } else {
                z = false;
            }
        } else {
            z = false;
        }
        if (bottomSheetBehavior.u) {
            int i4 = marginLayoutParams.rightMargin;
            int i5 = insets.right;
            if (i4 != i5) {
                marginLayoutParams.rightMargin = i5;
                z = true;
            }
        }
        if (bottomSheetBehavior.v) {
            int i6 = marginLayoutParams.topMargin;
            int i7 = insets.top;
            if (i6 != i7) {
                marginLayoutParams.topMargin = i7;
            } else {
                z3 = z;
            }
        } else {
            z3 = z;
        }
        if (z3) {
            view.setLayoutParams(marginLayoutParams);
        }
        view.setPadding(paddingLeft, view.getPaddingTop(), paddingRight, paddingBottom);
        boolean z4 = this.a;
        if (z4) {
            bottomSheetBehavior.n = insets2.bottom;
        }
        if (!z2 && !z4) {
            return windowInsetsCompat;
        }
        bottomSheetBehavior.p(false);
        return windowInsetsCompat;
    }
}
