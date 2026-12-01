package defpackage;

import android.window.OnBackInvokedCallback;
import androidx.appcompat.app.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class p8 implements OnBackInvokedCallback {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ p8(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    public final void onBackInvoked() {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                ((e) obj).w();
                break;
            case 1:
                ((fw0) obj).handleBackInvoked();
                break;
            case 2:
                ((r81) obj).dispatchOnBackCompleted();
                break;
            default:
                ((Runnable) obj).run();
                break;
        }
    }
}
