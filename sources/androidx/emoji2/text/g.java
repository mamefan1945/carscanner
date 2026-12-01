package androidx.emoji2.text;

import android.content.Context;
import defpackage.lu;
import defpackage.mq;
import java.util.concurrent.LinkedBlockingDeque;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g implements EmojiCompat.MetadataRepoLoader {
    public final Context a;

    public g(Context context) {
        this.a = context.getApplicationContext();
    }

    @Override // androidx.emoji2.text.EmojiCompat.MetadataRepoLoader
    public final void a(EmojiCompat.MetadataRepoLoaderCallback metadataRepoLoaderCallback) {
        mq mqVar = new mq("EmojiCompatInitializer");
        ThreadPoolExecutor threadPoolExecutor = new ThreadPoolExecutor(0, 1, 15L, TimeUnit.SECONDS, new LinkedBlockingDeque(), mqVar);
        threadPoolExecutor.allowCoreThreadTimeOut(true);
        threadPoolExecutor.execute(new lu(this, metadataRepoLoaderCallback, threadPoolExecutor, (byte) 3));
    }
}
