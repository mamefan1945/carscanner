package androidx.emoji2.text;

import android.os.Build;
import defpackage.jb;
import defpackage.k2;
import defpackage.uy1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends EmojiCompat.MetadataRepoLoaderCallback {
    public final /* synthetic */ c a;

    public b(c cVar) {
        this.a = cVar;
    }

    @Override // androidx.emoji2.text.EmojiCompat.MetadataRepoLoaderCallback
    public final void onFailed(Throwable th) {
        this.a.c.b(th);
    }

    @Override // androidx.emoji2.text.EmojiCompat.MetadataRepoLoaderCallback
    public final void onLoaded(MetadataRepo metadataRepo) {
        c cVar = this.a;
        if (metadataRepo == null) {
            cVar.c.b(new IllegalArgumentException("metadataRepo cannot be null"));
            return;
        }
        cVar.b = metadataRepo;
        MetadataRepo metadataRepo2 = cVar.b;
        EmojiCompat emojiCompat = cVar.c;
        cVar.a = new i(metadataRepo2, emojiCompat.f, emojiCompat.m, emojiCompat.h, emojiCompat.i, Build.VERSION.SDK_INT >= 34 ? uy1.c() : uy1.c());
        EmojiCompat emojiCompat2 = cVar.c;
        jb jbVar = emojiCompat2.b;
        ArrayList arrayList = new ArrayList(jbVar.c);
        emojiCompat2.a.writeLock().lock();
        try {
            emojiCompat2.c = (byte) 1;
            arrayList.addAll(jbVar);
            jbVar.clear();
            emojiCompat2.a.writeLock().unlock();
            for (int i = 0; i < arrayList.size(); i++) {
                d dVar = (d) arrayList.get(i);
                dVar.b.execute(new k2(dVar, (byte) 15));
            }
        } catch (Throwable th) {
            emojiCompat2.a.writeLock().unlock();
            throw th;
        }
    }
}
