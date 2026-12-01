package com.bumptech.glide;

import defpackage.mg0;
import java.util.Collections;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GlideExperiments {
    public final Map a;

    public GlideExperiments(mg0 mg0Var) {
        this.a = Collections.unmodifiableMap(new HashMap(mg0Var.a));
    }

    public boolean isEnabled(Class<Object> cls) {
        return this.a.containsKey(cls);
    }
}
