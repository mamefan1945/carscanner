package defpackage;

import android.os.Bundle;
import androidx.browser.customtabs.EngagementSignalsCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class vu implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ EngagementSignalsCallback b;
    public final /* synthetic */ int c;
    public final /* synthetic */ Bundle d;

    public /* synthetic */ vu(EngagementSignalsCallback engagementSignalsCallback, int i, Bundle bundle, byte b) {
        this.a = b;
        this.b = engagementSignalsCallback;
        this.c = i;
        this.d = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        switch (this.a) {
            case 0:
                this.b.onGreatestScrollPercentageIncreased(this.c, this.d);
                break;
            default:
                this.b.onGreatestScrollPercentageIncreased(this.c, this.d);
                break;
        }
    }
}
