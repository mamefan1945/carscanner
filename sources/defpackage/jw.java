package defpackage;

import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.ResourceEncoder;
import com.bumptech.glide.util.pool.GlideTrace;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jw {
    public Key a;
    public ResourceEncoder b;
    public bu0 c;

    public final void a(kw kwVar, Options options) {
        GlideTrace.beginSection("DecodeJob.encode");
        try {
            ((t50) kwVar).a().put(this.a, new xv(this.b, this.c, options));
        } finally {
            this.c.a();
            GlideTrace.endSection();
        }
    }
}
