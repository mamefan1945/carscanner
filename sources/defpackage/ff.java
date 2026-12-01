package defpackage;

import android.os.Handler;
import android.os.Message;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.request.target.PreloadTarget;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ff implements Handler.Callback {
    public final /* synthetic */ byte a;

    @Override // android.os.Handler.Callback
    public final boolean handleMessage(Message message) {
        switch (this.a) {
            case 0:
                int i = message.what;
                if (i == 0 || i == 1) {
                    message.obj.getClass();
                    ui2.a();
                }
                return false;
            case 1:
                if (message.what != 1) {
                    return false;
                }
                PreloadTarget preloadTarget = (PreloadTarget) message.obj;
                preloadTarget.d.clear(preloadTarget);
                return true;
            default:
                if (message.what != 1) {
                    return false;
                }
                ((Resource) message.obj).recycle();
                return true;
        }
    }
}
