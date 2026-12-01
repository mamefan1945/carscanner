package defpackage;

import android.content.Context;
import java.util.NoSuchElementException;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class br {
    public static final Object a = new Object();
    public static volatile br b;
    public final ConcurrentHashMap zza = new ConcurrentHashMap();

    public final void a(Context context, ni3 ni3Var) {
        try {
            context.unbindService(ni3Var);
        } catch (IllegalArgumentException | IllegalStateException | NoSuchElementException unused) {
        }
    }
}
