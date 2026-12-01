package defpackage;

import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import androidx.browser.customtabs.EngagementSignalsCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wu extends pj0 {
    public final Handler a = new Handler(Looper.getMainLooper());
    public final /* synthetic */ EngagementSignalsCallback b;

    public wu(EngagementSignalsCallback engagementSignalsCallback) {
        this.b = engagementSignalsCallback;
    }

    @Override // defpackage.qj0
    public final void onGreatestScrollPercentageIncreased(int i, Bundle bundle) {
        this.a.post(new vu(this.b, i, bundle, (byte) 0));
    }

    @Override // defpackage.qj0
    public final void onSessionEnded(boolean z, Bundle bundle) {
        this.a.post(new uu(this.b, z, bundle, (byte) 0));
    }

    @Override // defpackage.qj0
    public final void onVerticalScrollEvent(boolean z, Bundle bundle) {
        this.a.post(new uu(this.b, z, bundle, (byte) 1));
    }
}
