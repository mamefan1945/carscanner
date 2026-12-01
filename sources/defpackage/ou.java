package defpackage;

import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ou implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ String b;
    public final /* synthetic */ Bundle c;
    public final /* synthetic */ su d;

    public /* synthetic */ ou(su suVar, String str, Bundle bundle, byte b) {
        this.a = b;
        this.d = suVar;
        this.b = str;
        this.c = bundle;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Bundle bundle = this.c;
        String str = this.b;
        su suVar = this.d;
        switch (b) {
            case 0:
                suVar.b.extraCallback(str, bundle);
                break;
            default:
                suVar.b.onPostMessage(str, bundle);
                break;
        }
    }
}
