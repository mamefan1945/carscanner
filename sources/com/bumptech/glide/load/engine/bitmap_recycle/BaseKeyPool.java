package com.bumptech.glide.load.engine.bitmap_recycle;

import com.bumptech.glide.load.engine.bitmap_recycle.Poolable;
import com.bumptech.glide.util.Util;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
abstract class BaseKeyPool<T extends Poolable> {
    public final Queue a = Util.createQueue(20);

    public void offer(T t) {
        Queue queue = this.a;
        if (queue.size() < 20) {
            queue.offer(t);
        }
    }
}
