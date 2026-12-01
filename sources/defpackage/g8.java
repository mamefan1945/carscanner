package defpackage;

import com.bumptech.glide.util.Util;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g8 implements Executor {
    public static final /* synthetic */ g8 b = new g8(3);
    public static final /* synthetic */ g8 c = new g8(4);
    public static final /* synthetic */ g8 d = new g8(5);
    public static final /* synthetic */ g8 e = new g8(6);
    public static final /* synthetic */ g8 f = new g8(7);
    public final /* synthetic */ byte a;

    public /* synthetic */ g8(byte b2) {
        this.a = b2;
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        switch (this.a) {
            case 0:
                new Thread(runnable).start();
                break;
            case 1:
                Util.postOnUiThread(runnable);
                break;
            case 2:
                runnable.run();
                break;
            case 3:
                runnable.run();
                break;
            case 4:
                runnable.run();
                break;
            case 5:
                runnable.run();
                break;
            case 6:
                runnable.run();
                break;
            case 7:
                runnable.run();
                break;
            default:
                runnable.run();
                break;
        }
    }
}
