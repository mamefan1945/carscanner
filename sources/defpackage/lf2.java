package defpackage;

import android.graphics.Rect;
import android.view.RoundedCorner;
import android.view.WindowInsets;
import androidx.core.view.RoundedCornerCompat;
import androidx.core.view.WindowInsetsCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class lf2 extends kf2 {
    public lf2() {
    }

    @Override // androidx.core.view.j
    public void k(Rect rect) {
        this.f.setPrivacyIndicatorBounds(rect != null ? new Rect(rect) : null);
    }

    @Override // androidx.core.view.j
    public void l(int i, RoundedCornerCompat roundedCornerCompat) {
        RoundedCorner roundedCornerM;
        WindowInsets.Builder builder = this.f;
        int iA = RoundedCornerCompat.a(i);
        if (roundedCornerCompat != null) {
            xm1.k();
            roundedCornerM = f3.m(RoundedCornerCompat.a(roundedCornerCompat.getPosition()), roundedCornerCompat.getRadius(), roundedCornerCompat.getCenterX(), roundedCornerCompat.getCenterY());
        } else {
            roundedCornerM = null;
        }
        builder.setRoundedCorner(iA, roundedCornerM);
    }

    public lf2(WindowInsetsCompat windowInsetsCompat) {
        super(windowInsetsCompat);
    }
}
