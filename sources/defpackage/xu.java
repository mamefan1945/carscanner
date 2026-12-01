package defpackage;

import android.os.Binder;
import android.os.Bundle;
import androidx.browser.customtabs.EngagementSignalsCallback;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xu extends pj0 {
    public final Executor a;
    public final /* synthetic */ Executor b;
    public final /* synthetic */ EngagementSignalsCallback c;

    public xu(Executor executor, EngagementSignalsCallback engagementSignalsCallback) {
        this.b = executor;
        this.c = engagementSignalsCallback;
        this.a = executor;
    }

    @Override // defpackage.qj0
    public final void onGreatestScrollPercentageIncreased(int i, Bundle bundle) {
        long jClearCallingIdentity = Binder.clearCallingIdentity();
        try {
            this.a.execute(new vu(this.c, i, bundle, (byte) 1));
        } finally {
            Binder.restoreCallingIdentity(jClearCallingIdentity);
        }
    }

    @Override // defpackage.qj0
    public final void onSessionEnded(boolean z, Bundle bundle) {
        long jClearCallingIdentity = Binder.clearCallingIdentity();
        try {
            this.a.execute(new uu(this.c, z, bundle, (byte) 3));
        } finally {
            Binder.restoreCallingIdentity(jClearCallingIdentity);
        }
    }

    @Override // defpackage.qj0
    public final void onVerticalScrollEvent(boolean z, Bundle bundle) {
        long jClearCallingIdentity = Binder.clearCallingIdentity();
        try {
            this.a.execute(new uu(this.c, z, bundle, (byte) 2));
        } finally {
            Binder.restoreCallingIdentity(jClearCallingIdentity);
        }
    }
}
