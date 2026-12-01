package defpackage;

import com.google.android.material.progressindicator.BaseProgressIndicator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class se implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ BaseProgressIndicator b;

    public /* synthetic */ se(BaseProgressIndicator baseProgressIndicator, byte b) {
        this.a = b;
        this.b = baseProgressIndicator;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        BaseProgressIndicator baseProgressIndicator = this.b;
        switch (b) {
            case 0:
                BaseProgressIndicator.access$000(baseProgressIndicator);
                break;
            default:
                BaseProgressIndicator.access$100(baseProgressIndicator);
                baseProgressIndicator.lastShowStartTime = -1L;
                break;
        }
    }
}
