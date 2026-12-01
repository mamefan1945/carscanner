package com.bumptech.glide.provider;

import com.bumptech.glide.load.ResourceEncoder;
import defpackage.el1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ResourceEncoderRegistry {
    public final ArrayList a = new ArrayList();

    public synchronized <Z> void append(Class<Z> cls, ResourceEncoder<Z> resourceEncoder) {
        this.a.add(new el1(cls, resourceEncoder));
    }

    public synchronized <Z> ResourceEncoder<Z> get(Class<Z> cls) {
        int size = this.a.size();
        for (int i = 0; i < size; i++) {
            el1 el1Var = (el1) this.a.get(i);
            if (el1Var.a.isAssignableFrom(cls)) {
                return el1Var.b;
            }
        }
        return null;
    }

    public synchronized <Z> void prepend(Class<Z> cls, ResourceEncoder<Z> resourceEncoder) {
        this.a.add(0, new el1(cls, resourceEncoder));
    }
}
