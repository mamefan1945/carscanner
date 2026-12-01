package com.google.common.collect;

import com.google.common.collect.ImmutableList;
import com.google.common.collect.ImmutableSet;
import com.google.common.collect.d;
import defpackage.no;
import defpackage.oo;
import defpackage.po;
import java.util.function.BiConsumer;
import java.util.stream.Collector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class a {
    public static final Collector a;
    public static final Collector b;

    /* JADX WARN: Type inference failed for: r1v1, types: [mo] */
    /* JADX WARN: Type inference failed for: r1v3, types: [mo] */
    /* JADX WARN: Type inference failed for: r1v5, types: [mo] */
    static {
        final byte b2 = 1;
        a = Collector.of(new po((byte) 3), new BiConsumer() { // from class: mo
            @Override // java.util.function.BiConsumer
            public final void accept(Object obj, Object obj2) {
                switch (b2) {
                    case 0:
                        d dVar = (d) obj;
                        ri1 ri1Var = (ri1) obj2;
                        dVar.getClass();
                        if (!ri1Var.a.equals(ri1Var.b)) {
                            dVar.a.add(ri1Var);
                        } else {
                            jj1.h(nr2.h("range must not be empty, but was %s", ri1Var));
                        }
                        break;
                    case 1:
                        ((ImmutableList.Builder) obj).add(obj2);
                        break;
                    default:
                        ((ImmutableSet.Builder) obj).add(obj2);
                        break;
                }
            }
        }, new no((byte) 1), new oo((byte) 1), new Collector.Characteristics[0]);
        final byte b3 = 2;
        b = Collector.of(new po((byte) 0), new BiConsumer() { // from class: mo
            @Override // java.util.function.BiConsumer
            public final void accept(Object obj, Object obj2) {
                switch (b3) {
                    case 0:
                        d dVar = (d) obj;
                        ri1 ri1Var = (ri1) obj2;
                        dVar.getClass();
                        if (!ri1Var.a.equals(ri1Var.b)) {
                            dVar.a.add(ri1Var);
                        } else {
                            jj1.h(nr2.h("range must not be empty, but was %s", ri1Var));
                        }
                        break;
                    case 1:
                        ((ImmutableList.Builder) obj).add(obj2);
                        break;
                    default:
                        ((ImmutableSet.Builder) obj).add(obj2);
                        break;
                }
            }
        }, new no((byte) 2), new oo((byte) 2), new Collector.Characteristics[0]);
        final byte b4 = 0;
        Collector.of(new po((byte) 4), new BiConsumer() { // from class: mo
            @Override // java.util.function.BiConsumer
            public final void accept(Object obj, Object obj2) {
                switch (b4) {
                    case 0:
                        d dVar = (d) obj;
                        ri1 ri1Var = (ri1) obj2;
                        dVar.getClass();
                        if (!ri1Var.a.equals(ri1Var.b)) {
                            dVar.a.add(ri1Var);
                        } else {
                            jj1.h(nr2.h("range must not be empty, but was %s", ri1Var));
                        }
                        break;
                    case 1:
                        ((ImmutableList.Builder) obj).add(obj2);
                        break;
                    default:
                        ((ImmutableSet.Builder) obj).add(obj2);
                        break;
                }
            }
        }, new no((byte) 0), new oo((byte) 0), new Collector.Characteristics[0]);
    }
}
