package com.google.android.datatransport.runtime.retries;

import defpackage.qk;
import java.lang.Throwable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface Function<TInput, TResult, TException extends Throwable> {
    qk apply(Object obj);
}
