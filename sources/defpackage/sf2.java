package defpackage;

import android.graphics.Rect;
import android.view.WindowInsets;
import androidx.core.view.RoundedCornerCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.l;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class sf2 extends l {
    public sf2(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat, windowInsets);
    }

    @Override // androidx.core.view.n
    public Rect m() {
        Rect privacyIndicatorBounds = this.c.getPrivacyIndicatorBounds();
        if (privacyIndicatorBounds != null) {
            return new Rect(privacyIndicatorBounds);
        }
        return null;
    }

    @Override // androidx.core.view.n
    public RoundedCornerCompat n(int i) {
        return RoundedCornerCompat.b(this.c.getRoundedCorner(i));
    }

    public sf2(WindowInsetsCompat windowInsetsCompat, sf2 sf2Var) {
        super(windowInsetsCompat, sf2Var);
    }
}
