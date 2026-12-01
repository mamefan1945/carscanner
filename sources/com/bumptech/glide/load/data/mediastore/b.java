package com.bumptech.glide.load.data.mediastore;

import android.content.ContentResolver;
import com.bumptech.glide.load.engine.bitmap_recycle.ArrayPool;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b {
    public final ThumbnailQuery a;
    public final ArrayPool b;
    public final ContentResolver c;
    public final List d;

    public b(List list, ThumbnailQuery thumbnailQuery, ArrayPool arrayPool, ContentResolver contentResolver) {
        this.a = thumbnailQuery;
        this.b = arrayPool;
        this.c = contentResolver;
        this.d = list;
    }
}
