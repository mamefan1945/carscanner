package androidx.core.view;

import android.graphics.Rect;
import android.view.View;
import androidx.core.graphics.Insets;
import defpackage.jj1;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class n {
    public static final WindowInsetsCompat b = new WindowInsetsCompat.Builder().build().consumeDisplayCutout().consumeStableInsets().consumeSystemWindowInsets();
    public final WindowInsetsCompat a;

    public n(WindowInsetsCompat windowInsetsCompat) {
        this.a = windowInsetsCompat;
    }

    public WindowInsetsCompat a() {
        return this.a;
    }

    public WindowInsetsCompat b() {
        return this.a;
    }

    public WindowInsetsCompat c() {
        return this.a;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof n)) {
            return false;
        }
        n nVar = (n) obj;
        return w() == nVar.w() && v() == nVar.v() && Objects.equals(q(), nVar.q()) && Objects.equals(o(), nVar.o()) && Objects.equals(h(), nVar.h());
    }

    public List<Rect> f(int i) {
        return Collections.EMPTY_LIST;
    }

    public List<Rect> g(int i) {
        return Collections.EMPTY_LIST;
    }

    public DisplayCutoutCompat h() {
        return null;
    }

    public int hashCode() {
        return Objects.hash(Boolean.valueOf(w()), Boolean.valueOf(v()), q(), o(), h());
    }

    public DisplayShapeCompat i() {
        return DisplayShapeCompat.b;
    }

    public Insets j(int i) {
        return Insets.NONE;
    }

    public Insets k(int i) {
        if ((i & 8) == 0) {
            return Insets.NONE;
        }
        jj1.h("Unable to query the maximum insets for IME");
        return null;
    }

    public Insets l() {
        return q();
    }

    public Rect m() {
        return null;
    }

    public RoundedCornerCompat n(int i) {
        return null;
    }

    public Insets o() {
        return Insets.NONE;
    }

    public Insets p() {
        return q();
    }

    public Insets q() {
        return Insets.NONE;
    }

    public Insets r() {
        return q();
    }

    public WindowInsetsCompat u(int i, int i2, int i3, int i4) {
        return b;
    }

    public boolean v() {
        return false;
    }

    public boolean w() {
        return false;
    }

    public boolean x(int i) {
        return true;
    }

    public void t() {
    }

    public void A(Insets insets) {
    }

    public void B(WindowInsetsCompat windowInsetsCompat) {
    }

    public void C(Insets insets) {
    }

    public void D(int i) {
    }

    public void E(Rect[][] rectArr) {
    }

    public void F(Rect[][] rectArr) {
    }

    public void d(View view) {
    }

    public void e(WindowInsetsCompat windowInsetsCompat) {
    }

    public void s(View view) {
    }

    public void y(DisplayShapeCompat displayShapeCompat) {
    }

    public void z(Insets[] insetsArr) {
    }
}
