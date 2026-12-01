package androidx.emoji2.text;

import android.content.Context;
import android.database.ContentObserver;
import android.graphics.Typeface;
import android.net.Uri;
import android.os.Handler;
import android.os.SystemClock;
import androidx.tracing.Trace;
import defpackage.ac0;
import defpackage.bc0;
import defpackage.g72;
import defpackage.lq;
import defpackage.nb0;
import defpackage.ob0;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Objects;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class FontRequestEmojiCompatConfig extends EmojiCompat.Config {
    public static final FontProviderHelper k = new FontProviderHelper();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class ExponentialBackoffRetryPolicy extends RetryPolicy {
        public final long a;
        public long b;

        public ExponentialBackoffRetryPolicy(long j) {
            this.a = j;
        }

        @Override // androidx.emoji2.text.FontRequestEmojiCompatConfig.RetryPolicy
        public long getRetryDelay() {
            if (this.b == 0) {
                this.b = SystemClock.uptimeMillis();
                return 0L;
            }
            long jUptimeMillis = SystemClock.uptimeMillis() - this.b;
            long j = this.a;
            if (jUptimeMillis > j) {
                return -1L;
            }
            return Math.min(Math.max(jUptimeMillis, 1000L), j - jUptimeMillis);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class FontProviderHelper {
        public Typeface buildTypeface(Context context, bc0 bc0Var) {
            bc0[] bc0VarArr = {bc0Var};
            boolean z = g72.DOWNLOADABLE_FALLBACK_DEBUG;
            Trace.beginSection("TypefaceCompat.createFromFontInfo");
            try {
                return g72.a.b(context, bc0VarArr, 0);
            } finally {
                Trace.endSection();
            }
        }

        public ac0 fetchFonts(Context context, ob0 ob0Var) {
            Object[] objArr = {ob0Var};
            ArrayList arrayList = new ArrayList(1);
            Object obj = objArr[0];
            Objects.requireNonNull(obj);
            arrayList.add(obj);
            return nb0.a(context, Collections.unmodifiableList(arrayList));
        }

        public void registerObserver(Context context, Uri uri, ContentObserver contentObserver) {
            context.getContentResolver().registerContentObserver(uri, false, contentObserver);
        }

        public void unregisterObserver(Context context, ContentObserver contentObserver) {
            context.getContentResolver().unregisterContentObserver(contentObserver);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class RetryPolicy {
        public abstract long getRetryDelay();
    }

    public FontRequestEmojiCompatConfig(Context context, ob0 ob0Var) {
        super(new j(context, ob0Var, k));
    }

    @Deprecated
    public FontRequestEmojiCompatConfig setHandler(Handler handler) {
        if (handler == null) {
            return this;
        }
        setLoadingExecutor(new lq(handler, (byte) 0));
        return this;
    }

    public FontRequestEmojiCompatConfig setLoadingExecutor(Executor executor) {
        j jVar = (j) getMetadataRepoLoader();
        synchronized (jVar.d) {
            jVar.f = executor;
        }
        return this;
    }

    public FontRequestEmojiCompatConfig setRetryPolicy(RetryPolicy retryPolicy) {
        j jVar = (j) getMetadataRepoLoader();
        synchronized (jVar.d) {
            jVar.h = retryPolicy;
        }
        return this;
    }

    public FontRequestEmojiCompatConfig(Context context, ob0 ob0Var, FontProviderHelper fontProviderHelper) {
        super(new j(context, ob0Var, fontProviderHelper));
    }
}
