package defpackage;

import android.content.ComponentName;
import android.content.Context;
import androidx.work.Clock;
import androidx.work.Logger;
import androidx.work.impl.background.systemjob.SystemJobService;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n02 {
    public static final String d = Logger.tagWithPrefix("SystemJobInfoConverter");
    public final ComponentName a;
    public final Clock b;
    public final boolean c;

    public n02(Context context, Clock clock, boolean z) {
        this.b = clock;
        this.a = new ComponentName(context.getApplicationContext(), (Class<?>) SystemJobService.class);
        this.c = z;
    }
}
