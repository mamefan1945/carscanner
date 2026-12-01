package defpackage;

import android.view.DisplayShape;
import androidx.core.graphics.Insets;
import androidx.core.view.DisplayShapeCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.p;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class mf2 extends lf2 {
    public mf2() {
    }

    @Override // androidx.core.view.j
    public void g(DisplayShapeCompat displayShapeCompat) {
        DisplayShape displayShapeA;
        if (displayShapeCompat == null) {
            DisplayShapeCompat displayShapeCompat2 = DisplayShapeCompat.b;
            displayShapeA = null;
        } else {
            displayShapeA = displayShapeCompat.a.a();
        }
        if (displayShapeA != null) {
            this.f.setDisplayShape(displayShapeA);
        } else {
            this.c = displayShapeCompat;
        }
    }

    @Override // defpackage.kf2, androidx.core.view.j
    public void h(int i, Insets insets) {
        this.f.setInsets(p.a(i), insets.toPlatformInsets());
    }

    @Override // defpackage.kf2, androidx.core.view.j
    public void i(int i, Insets insets) {
        this.f.setInsetsIgnoringVisibility(p.a(i), insets.toPlatformInsets());
    }

    @Override // defpackage.kf2, androidx.core.view.j
    public void q(int i, boolean z) {
        this.f.setVisible(p.a(i), z);
    }

    public mf2(WindowInsetsCompat windowInsetsCompat) {
        super(windowInsetsCompat);
    }
}
