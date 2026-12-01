package defpackage;

import android.content.ContentResolver;
import android.content.Context;
import androidx.media.MediaSessionManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ty0 {
    public static final boolean c = MediaSessionManager.b;
    public final Context a;
    public final ContentResolver b;

    public ty0(Context context) {
        this.a = context;
        this.b = context.getContentResolver();
        this.a = context;
    }

    public final boolean a(wy0 wy0Var, String str) {
        int i = wy0Var.b;
        Context context = this.a;
        if (i < 0) {
            return context.getPackageManager().checkPermission(str, wy0Var.a) == 0;
        }
        return context.checkPermission(str, i, wy0Var.c) == 0;
    }
}
