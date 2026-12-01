package androidx.core.view;

import android.view.DisplayShape;
import android.view.View;
import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import defpackage.sf2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class m extends sf2 {
    public static final WindowInsetsCompat x = WindowInsetsCompat.toWindowInsetsCompat(WindowInsets.CONSUMED);

    public m(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat, windowInsets);
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public DisplayShapeCompat i() {
        DisplayShapeCompat displayShapeCompat = this.i;
        if (displayShapeCompat != null) {
            return displayShapeCompat;
        }
        DisplayShape displayShape = this.c.getDisplayShape();
        if (displayShape != null) {
            return new DisplayShapeCompat(displayShape);
        }
        DisplayShapeCompat displayShapeCompat2 = DisplayShapeCompat.b;
        return null;
    }

    @Override // androidx.core.view.l, androidx.core.view.k, androidx.core.view.n
    public Insets j(int i) {
        return Insets.toCompatInsets(this.c.getInsets(p.a(i)));
    }

    @Override // androidx.core.view.l, androidx.core.view.k, androidx.core.view.n
    public Insets k(int i) {
        return Insets.toCompatInsets(this.c.getInsetsIgnoringVisibility(p.a(i)));
    }

    @Override // androidx.core.view.l, androidx.core.view.k, androidx.core.view.n
    public boolean x(int i) {
        return this.c.isVisible(p.a(i));
    }

    public m(WindowInsetsCompat windowInsetsCompat, m mVar) {
        super(windowInsetsCompat, mVar);
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public void s(View view) {
    }
}
