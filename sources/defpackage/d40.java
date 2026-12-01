package defpackage;

import android.os.Trace;
import androidx.emoji2.text.EmojiCompat;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d40 implements Runnable {
    public static final /* synthetic */ d40 b = new d40(1);
    public static final /* synthetic */ d40 c = new d40(2);
    public final /* synthetic */ byte a;

    public /* synthetic */ d40(byte b2) {
        this.a = b2;
    }

    @Override // java.lang.Runnable
    public final void run() {
        switch (this.a) {
            case 0:
                try {
                    Method method = c42.b;
                    Trace.beginSection("EmojiCompat.EmojiCompatInitializer.run");
                    if (EmojiCompat.isConfigured()) {
                        EmojiCompat.get().load();
                        break;
                    }
                    return;
                } finally {
                    Method method2 = c42.b;
                    Trace.endSection();
                }
            case 1:
            default:
                return;
        }
    }

    private final /* synthetic */ void a() {
    }

    private final /* synthetic */ void b() {
    }
}
