package defpackage;

import android.os.Looper;
import android.os.Message;
import android.util.Log;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.internal.zacs;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ck2 extends yk2 {
    public final /* synthetic */ zacs a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ck2(zacs zacsVar, Looper looper) {
        super(looper, (byte) 0);
        this.a = zacsVar;
    }

    @Override // android.os.Handler
    public final void handleMessage(Message message) {
        int i = message.what;
        if (i != 0) {
            if (i == 1) {
                RuntimeException runtimeException = (RuntimeException) message.obj;
                Log.e("TransformedResultImpl", "Runtime exception on the transformation worker thread: ".concat(String.valueOf(runtimeException.getMessage())));
                throw runtimeException;
            }
            StringBuilder sb = new StringBuilder(String.valueOf(i).length() + 59);
            sb.append("TransformationResultHandler received unknown message type: ");
            sb.append(i);
            Log.e("TransformedResultImpl", sb.toString());
            return;
        }
        PendingResult pendingResult = (PendingResult) message.obj;
        zacs zacsVar = this.a;
        synchronized (zacsVar.e) {
            try {
                zacs zacsVar2 = zacsVar.b;
                e03.g(zacsVar2);
                if (pendingResult == null) {
                    zacsVar2.b(new Status(13, "Transform returned null"));
                } else if (pendingResult instanceof ak2) {
                    zacsVar2.b(((ak2) pendingResult).a);
                } else {
                    zacsVar2.zaa(pendingResult);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
