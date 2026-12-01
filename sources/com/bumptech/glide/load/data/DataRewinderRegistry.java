package com.bumptech.glide.load.data;

import com.bumptech.glide.util.Preconditions;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DataRewinderRegistry {
    public static final a b = new a();
    public final HashMap a = new HashMap();

    public synchronized <T> DataRewinder<T> build(T t) {
        DataRewinder.Factory factory;
        try {
            Preconditions.checkNotNull(t);
            factory = (DataRewinder.Factory) this.a.get(t.getClass());
            if (factory == null) {
                for (DataRewinder.Factory factory2 : this.a.values()) {
                    if (factory2.getDataClass().isAssignableFrom(t.getClass())) {
                        factory = factory2;
                        break;
                    }
                }
            }
            if (factory == null) {
                factory = b;
            }
        } catch (Throwable th) {
            throw th;
        }
        return factory.build(t);
    }

    public synchronized void register(DataRewinder.Factory<?> factory) {
        this.a.put(factory.getDataClass(), factory);
    }
}
