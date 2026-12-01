package defpackage;

import android.content.Context;
import android.os.Handler;
import android.os.Looper;
import com.bumptech.glide.Glide;
import com.microsoft.maui.PlatformInterop;
import com.microsoft.maui.PlatformLogger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class wx0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ xx0 b;

    public /* synthetic */ wx0(xx0 xx0Var, byte b) {
        this.a = b;
        this.b = xx0Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        xx0 xx0Var = this.b;
        switch (b) {
            case 0:
                wx0 wx0Var = new wx0(xx0Var, (byte) 1);
                Looper mainLooper = Looper.getMainLooper();
                if (!mainLooper.isCurrentThread()) {
                    new Handler(mainLooper).post(wx0Var);
                } else {
                    wx0Var.run();
                }
                break;
            default:
                Context context = xx0Var.d;
                if (!PlatformInterop.isContextDestroyed(context)) {
                    Glide.with(context).clear(xx0Var);
                } else {
                    PlatformLogger platformLogger = xx0.h;
                    if (platformLogger.isVerboseLoggable) {
                        platformLogger.v("clear() skipped - context destroyed: " + xx0Var.f);
                    }
                }
                break;
        }
    }
}
