package defpackage;

import android.view.WindowInsets;
import androidx.core.graphics.Insets;
import androidx.core.view.DisplayCutoutCompat;
import androidx.core.view.DisplayShapeCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.j;
import androidx.core.view.n;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class jf2 extends j {
    public final WindowInsets.Builder f;

    public jf2(WindowInsetsCompat windowInsetsCompat) {
        super(windowInsetsCompat);
        WindowInsets windowInsets = windowInsetsCompat.toWindowInsets();
        this.f = windowInsets != null ? if2.d(windowInsets) : if2.c();
    }

    @Override // androidx.core.view.j
    public WindowInsetsCompat b() {
        a();
        WindowInsetsCompat windowInsetsCompat = WindowInsetsCompat.toWindowInsetsCompat(this.f.build());
        windowInsetsCompat.a.z(this.b);
        DisplayShapeCompat displayShapeCompat = this.c;
        n nVar = windowInsetsCompat.a;
        nVar.y(displayShapeCompat);
        nVar.E(this.d);
        nVar.F(this.e);
        return windowInsetsCompat;
    }

    @Override // androidx.core.view.j
    public void f(DisplayCutoutCompat displayCutoutCompat) {
        this.f.setDisplayCutout(displayCutoutCompat != null ? displayCutoutCompat.a : null);
    }

    @Override // androidx.core.view.j
    public void j(Insets insets) {
        this.f.setMandatorySystemGestureInsets(insets.toPlatformInsets());
    }

    @Override // androidx.core.view.j
    public void m(Insets insets) {
        this.f.setStableInsets(insets.toPlatformInsets());
    }

    @Override // androidx.core.view.j
    public void n(Insets insets) {
        this.f.setSystemGestureInsets(insets.toPlatformInsets());
    }

    @Override // androidx.core.view.j
    public void o(Insets insets) {
        this.f.setSystemWindowInsets(insets.toPlatformInsets());
    }

    @Override // androidx.core.view.j
    public void p(Insets insets) {
        this.f.setTappableElementInsets(insets.toPlatformInsets());
    }

    public jf2() {
        this.f = if2.c();
    }
}
