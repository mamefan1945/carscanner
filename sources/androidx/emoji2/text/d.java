package androidx.emoji2.text;

import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d {
    public final EmojiCompat.InitCallback a;
    public final Executor b;

    public d(Executor executor, EmojiCompat.InitCallback initCallback) {
        this.a = initCallback;
        this.b = executor;
    }
}
