package defpackage;

import android.app.Activity;
import android.os.Build;
import androidx.core.view.WindowInsetsCompat;
import androidx.window.layout.WindowMetrics;
import androidx.window.layout.WindowMetricsCalculator;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ag2 implements WindowMetricsCalculator {
    public final cy a;

    public ag2() {
        cy.Companion.getClass();
        cy cyVar = Build.VERSION.SDK_INT >= 34 ? dy.INSTANCE : ey.INSTANCE;
        cyVar.getClass();
        this.a = cyVar;
        new ArrayList(new za(new Integer[]{Integer.valueOf(WindowInsetsCompat.Type.statusBars()), Integer.valueOf(WindowInsetsCompat.Type.navigationBars()), Integer.valueOf(WindowInsetsCompat.Type.captionBar()), Integer.valueOf(WindowInsetsCompat.Type.ime()), Integer.valueOf(WindowInsetsCompat.Type.systemGestures()), Integer.valueOf(WindowInsetsCompat.Type.mandatorySystemGestures()), Integer.valueOf(WindowInsetsCompat.Type.tappableElement()), Integer.valueOf(WindowInsetsCompat.Type.displayCutout())}));
    }

    @Override // androidx.window.layout.WindowMetricsCalculator
    public final WindowMetrics a(Activity activity) {
        activity.getClass();
        cg2.Companion.getClass();
        return bg2.a().a(activity, this.a);
    }
}
