package defpackage;

import android.content.Intent;
import android.content.IntentSender;
import android.os.Bundle;
import androidx.activity.result.contract.ActivityResultContract;
import androidx.browser.auth.AuthTabCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class gq implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ int c;
    public final /* synthetic */ Object d;

    public /* synthetic */ gq(Object obj, int i, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = i;
        this.d = obj2;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Object obj = this.d;
        int i = this.c;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                ((hq) obj2).dispatchResult(i, ((ActivityResultContract.SynchronousResult) obj).getValue());
                break;
            case 1:
                ((hq) obj2).dispatchResult(i, 0, new Intent().setAction(k3.ACTION_INTENT_SENDER_REQUEST).putExtra(k3.EXTRA_SEND_INTENT_EXCEPTION, (IntentSender.SendIntentException) obj));
                break;
            default:
                ((AuthTabCallback) obj2).onNavigationEvent(i, (Bundle) obj);
                break;
        }
    }
}
