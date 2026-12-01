package defpackage;

import android.view.WindowInsets;
import androidx.core.view.DisplayCutoutCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.k;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class qf2 extends pf2 {
    public qf2(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat, windowInsets);
    }

    @Override // androidx.core.view.n
    public WindowInsetsCompat a() {
        return WindowInsetsCompat.toWindowInsetsCompat(this.c.consumeDisplayCutout());
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof qf2)) {
            return false;
        }
        qf2 qf2Var = (qf2) obj;
        return Objects.equals(this.c, qf2Var.c) && Objects.equals(this.g, qf2Var.g) && k.P(this.h, qf2Var.h);
    }

    @Override // androidx.core.view.n
    public DisplayCutoutCompat h() {
        return DisplayCutoutCompat.b(this.c.getDisplayCutout());
    }

    @Override // androidx.core.view.n
    public int hashCode() {
        return this.c.hashCode();
    }

    public qf2(WindowInsetsCompat windowInsetsCompat, qf2 qf2Var) {
        super(windowInsetsCompat, qf2Var);
    }
}
