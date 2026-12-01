package com.bumptech.glide.provider;

import com.bumptech.glide.load.Encoder;
import defpackage.f50;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class EncoderRegistry {
    public final ArrayList a = new ArrayList();

    public synchronized <T> void append(Class<T> cls, Encoder<T> encoder) {
        this.a.add(new f50(cls, encoder));
    }

    public synchronized <T> Encoder<T> getEncoder(Class<T> cls) {
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            f50 f50Var = (f50) obj;
            if (f50Var.a.isAssignableFrom(cls)) {
                return f50Var.b;
            }
        }
        return null;
    }

    public synchronized <T> void prepend(Class<T> cls, Encoder<T> encoder) {
        this.a.add(0, new f50(cls, encoder));
    }
}
