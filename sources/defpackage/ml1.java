package defpackage;

import android.graphics.Typeface;
import android.os.Handler;
import android.os.Looper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ml1 {
    public final void a(int i) {
        new Handler(Looper.getMainLooper()).post(new ll1(this, i, (byte) 0));
    }

    public abstract void c(Typeface typeface);

    public void b(int i) {
    }
}
