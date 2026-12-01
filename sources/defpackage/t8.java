package defpackage;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import androidx.work.impl.constraints.trackers.BroadcastReceiverConstraintTracker;
import com.bumptech.glide.manager.h;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t8 extends BroadcastReceiver {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ t8(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.content.BroadcastReceiver
    public final void onReceive(Context context, Intent intent) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                ((u8) obj).d();
                break;
            case 1:
                context.getClass();
                intent.getClass();
                ((BroadcastReceiverConstraintTracker) obj).onBroadcastReceive(intent);
                break;
            case 2:
                h.g.execute(new xv1((h) obj, (byte) 2));
                break;
            default:
                ((sz2) obj).a(intent);
                break;
        }
    }
}
