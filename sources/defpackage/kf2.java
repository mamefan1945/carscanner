package defpackage;

import androidx.core.graphics.Insets;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.o;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class kf2 extends jf2 {
    public kf2() {
    }

    @Override // androidx.core.view.j
    public void h(int i, Insets insets) {
        this.f.setInsets(o.a(i), insets.toPlatformInsets());
    }

    @Override // androidx.core.view.j
    public void i(int i, Insets insets) {
        this.f.setInsetsIgnoringVisibility(o.a(i), insets.toPlatformInsets());
    }

    @Override // androidx.core.view.j
    public void q(int i, boolean z) {
        this.f.setVisible(o.a(i), z);
    }

    public kf2(WindowInsetsCompat windowInsetsCompat) {
        super(windowInsetsCompat);
    }
}
