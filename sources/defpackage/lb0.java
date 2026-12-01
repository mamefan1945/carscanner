package defpackage;

import android.content.ContentProviderClient;
import android.content.Context;
import android.net.Uri;
import java.util.concurrent.ExecutorService;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lb0 {
    public final /* synthetic */ byte a;
    public final ContentProviderClient b;

    public lb0(Context context, Uri uri, byte b) {
        this.a = b;
        switch (b) {
            case 1:
                this.b = context.getContentResolver().acquireUnstableContentProviderClient(uri);
                break;
            default:
                this.b = context.getContentResolver().acquireUnstableContentProviderClient(uri);
                break;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void a() throws Exception {
        byte b = this.a;
        ContentProviderClient contentProviderClient = this.b;
        switch (b) {
            case 0:
                if (contentProviderClient != 0) {
                    contentProviderClient.release();
                }
                break;
            default:
                if (contentProviderClient != 0) {
                    if (contentProviderClient instanceof AutoCloseable) {
                        contentProviderClient.close();
                    } else if (!(contentProviderClient instanceof ExecutorService)) {
                        contentProviderClient.release();
                    } else {
                        dw.y((ExecutorService) contentProviderClient);
                    }
                }
                break;
        }
    }
}
